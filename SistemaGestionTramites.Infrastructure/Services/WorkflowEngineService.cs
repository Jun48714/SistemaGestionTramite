using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Domain.Constants;
using DomainEnums = SistemaGestionTramites.Domain.Enums;
using SistemaGestionTramites.Domain.Interfaces;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Infrastructure.Services;

public class WorkflowEngineService : IWorkflowEngineService
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ITramiteNotificationService _notificationService;
    private readonly TicketCodeGenerator _ticketCodeGenerator;
    private readonly ILogger<WorkflowEngineService> _logger;

    public WorkflowEngineService(
        SistemaGestionTramitesDbContext context,
        ITramiteNotificationService notificationService,
        TicketCodeGenerator ticketCodeGenerator,
        ILogger<WorkflowEngineService> logger)
    {
        _context = context;
        _notificationService = notificationService;
        _ticketCodeGenerator = ticketCodeGenerator;
        _logger = logger;
    }

    public async Task<Guid> CreateTramiteAsync(
        Guid tramiteTypeId,
        Guid applicantUserId,
        string title,
        string? description,
        byte priority,
        Dictionary<string, object>? fields,
        CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);
        
        try
        {
            // 1. Obtener TramiteType y validar
            var tramiteType = await _context.TramiteTypes
                .Include(t => t.WorkflowDefinitions)
                .Include(t => t.InitialArea)
                .FirstOrDefaultAsync(t => t.TramiteTypeId == tramiteTypeId && t.IsActive, cancellationToken);

            if (tramiteType == null)
                throw new InvalidOperationException($"Tipo de trámite {tramiteTypeId} no encontrado o inactivo");

            // 2. Obtener WorkflowDefinition activo
            var workflowDefinition = tramiteType.CurrentWorkflowDefinitionId.HasValue
                ? await _context.WorkflowDefinitions
                    .FirstOrDefaultAsync(w => w.WorkflowDefinitionId == tramiteType.CurrentWorkflowDefinitionId.Value && w.IsActive, cancellationToken)
                : await _context.WorkflowDefinitions
                    .Where(w => w.TramiteTypeId == tramiteTypeId && w.IsActive)
                    .OrderByDescending(w => w.Version)
                    .FirstOrDefaultAsync(cancellationToken);

            WorkflowStepDefinition? initialStep = null;
            Guid? initialAreaId = null;
            string? initialAreaName = null;

            if (workflowDefinition != null)
            {
                // 3. Encontrar StepDefinition inicial del workflow
                initialStep = await _context.WorkflowStepDefinitions
                    .Include(s => s.Area)
                    .Where(s => s.WorkflowDefinitionId == workflowDefinition.WorkflowDefinitionId)
                    .OrderBy(s => s.IsInitial ? 0 : 1)
                    .ThenBy(s => s.SortOrder)
                    .FirstOrDefaultAsync(cancellationToken);

                if (initialStep != null)
                {
                    initialAreaId = initialStep.AreaId;
                    initialAreaName = initialStep.Area?.Name;
                }
            }

            // Si no hay workflow o no hay step inicial, usar InitialAreaId del TramiteType
            if (initialAreaId == null && tramiteType.InitialAreaId.HasValue)
            {
                initialAreaId = tramiteType.InitialAreaId.Value;
                initialAreaName = tramiteType.InitialArea?.Name ?? "Área asignada";
            }

            // Si aún no hay área, error
            if (initialAreaId == null)
                throw new InvalidOperationException($"No hay workflow activo ni área inicial definida para el tipo de trámite '{tramiteType.Name}'. Por favor, asigne un área destino inicial al tipo de trámite.");

            // Si no hay workflow activo (o no tiene steps), crear/obtener uno automáticamente usando el área inicial
            if (workflowDefinition == null || initialStep == null)
            {
                var defaultInitialStep = await GetOrCreateDefaultStepDefinitionAsync(
                    tramiteTypeId,
                    initialAreaId.Value,
                    cancellationToken);

                initialStep ??= defaultInitialStep;
                workflowDefinition ??= await _context.WorkflowDefinitions
                    .FirstOrDefaultAsync(w => w.WorkflowDefinitionId == defaultInitialStep.WorkflowDefinitionId, cancellationToken);
            }

            var workflowDefinitionId = workflowDefinition?.WorkflowDefinitionId ?? initialStep!.WorkflowDefinitionId;

            // 4. Generar TicketCode
            var ticketCode = await _ticketCodeGenerator.GenerateTicketCodeAsync(cancellationToken);

            // 5. Crear Tramite
            var tramite = new Tramite
            {
                TramiteId = Guid.NewGuid(),
                TicketCode = ticketCode,
                TramiteTypeId = tramiteTypeId,
                WorkflowDefinitionId = workflowDefinitionId,
                ApplicantUserId = applicantUserId,
                Title = title,
                Description = description,
                Priority = priority,
                StatusId = (byte)DomainEnums.TramiteStatus.EN_PROCESO,
                CurrentStepDefinitionId = initialStep?.StepDefinitionId,
                CurrentAreaId = initialAreaId!.Value,
                CreatedAt = DateTime.UtcNow
            };

            _context.Tramites.Add(tramite);

            // 6. Crear TramiteStepInstance (solo si hay step definition, sino crear uno básico)
            TramiteStepInstance stepInstance;
            if (initialStep != null)
            {
                stepInstance = new TramiteStepInstance
                {
                    StepInstanceId = Guid.NewGuid(),
                    TramiteId = tramite.TramiteId,
                    StepDefinitionId = initialStep.StepDefinitionId,
                    AreaId = initialStep.AreaId,
                    StartedAt = DateTime.UtcNow
                };
            }
            else
            {
                // Crear un step definition temporal para trámites sin workflow
                var tempStepDef = await GetOrCreateDefaultStepDefinitionAsync(tramiteTypeId, initialAreaId.Value, cancellationToken);
                
                stepInstance = new TramiteStepInstance
                {
                    StepInstanceId = Guid.NewGuid(),
                    TramiteId = tramite.TramiteId,
                    StepDefinitionId = tempStepDef.StepDefinitionId,
                    AreaId = initialAreaId.Value,
                    StartedAt = DateTime.UtcNow
                };

                // Actualizar el tramite con el step definition
                tramite.CurrentStepDefinitionId = tempStepDef.StepDefinitionId;
            }

            _context.TramiteStepInstances.Add(stepInstance);

            // 7. Crear TramiteAssignment
            var assignment = new TramiteAssignment
            {
                AssignmentId = Guid.NewGuid(),
                TramiteId = tramite.TramiteId,
                StepInstanceId = stepInstance.StepInstanceId,
                AreaId = initialAreaId.Value,
                AssignedToUserId = null, // Se asigna al área, no a usuario específico
                Status = (byte)DomainEnums.AssignmentStatus.PENDIENTE,
                CreatedAt = DateTime.UtcNow
            };

            _context.TramiteAssignments.Add(assignment);

            // 8. Guardar campos dinámicos
            if (fields != null && fields.Any())
            {
                foreach (var field in fields)
                {
                    var fieldValue = new TramiteFieldValue
                    {
                        TramiteFieldValueId = Guid.NewGuid(),
                        TramiteId = tramite.TramiteId,
                        FieldKey = field.Key,
                        ValueText = field.Value?.ToString(),
                        UpdatedAt = DateTime.UtcNow
                    };

                    // Intentar parsear según el tipo
                    if (decimal.TryParse(field.Value?.ToString(), out var numValue))
                        fieldValue.ValueNumber = numValue;
                    else if (DateTime.TryParse(field.Value?.ToString(), out var dateValue))
                        fieldValue.ValueDate = dateValue;
                    else if (bool.TryParse(field.Value?.ToString(), out var boolValue))
                        fieldValue.ValueBool = boolValue;

                    _context.TramiteFieldValues.Add(fieldValue);
                }
            }

            // 9. Obtener ActionType para CREAR/DERIVAR
            var createActionType = await _context.ActionTypes
                .FirstOrDefaultAsync(a => a.Code == ActionCodes.DERIVAR || a.Code == "CREAR", cancellationToken);

            if (createActionType != null)
            {
                // 10. Registrar TramiteAction inicial
                var initialAction = new TramiteAction
                {
                    ActionId = Guid.NewGuid(),
                    TramiteId = tramite.TramiteId,
                    ToStepInstanceId = stepInstance.StepInstanceId,
                    ActionTypeId = createActionType.ActionTypeId,
                    PerformedByUserId = applicantUserId,
                    PerformedAt = DateTime.UtcNow,
                    PublicNotes = $"Trámite creado y derivado a {initialAreaName ?? "Área asignada"}"
                };

                _context.TramiteActions.Add(initialAction);
            }

            // 11. Guardar cambios
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            // 12. Emitir SignalR event
            await _notificationService.NotifyTramiteUpdatedAsync(
                tramite.TramiteId,
                tramite.TicketCode,
                tramite.StatusId,
                tramite.CurrentAreaId,
                initialAreaName,
                createActionType?.Code,
                cancellationToken);

            _logger.LogInformation("Trámite {TicketCode} creado exitosamente", ticketCode);

            return tramite.TramiteId;
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error al crear trámite");
            throw;
        }
    }

    public async Task PerformActionAsync(
        Guid tramiteId,
        string actionCode,
        Guid performedByUserId,
        string? notes = null,
        string? publicNotes = null,
        Guid? toAreaId = null,
        Guid? assignedToUserId = null,
        CancellationToken cancellationToken = default)
    {
        using var transaction = await _context.Database.BeginTransactionAsync(cancellationToken);

        try
        {
            // 1. Obtener Tramite con relaciones
            var tramite = await _context.Tramites
                .Include(t => t.CurrentStepDefinition)
                .Include(t => t.CurrentArea)
                .Include(t => t.Status)
                .FirstOrDefaultAsync(t => t.TramiteId == tramiteId, cancellationToken);

            if (tramite == null)
                throw new InvalidOperationException($"Trámite {tramiteId} no encontrado");

            if (tramite.CurrentStepDefinitionId == null)
                throw new InvalidOperationException($"Trámite {tramiteId} no tiene step actual");

            // 2. Validar que el usuario pertenece al área actual (o es Admin)
            // Esta validación se puede hacer con ICurrentUser, pero por ahora la omitimos
            // TODO: Agregar validación de permisos

            // 3. Buscar ActionType
            var actionType = await _context.ActionTypes
                .FirstOrDefaultAsync(a => a.Code == actionCode && a.IsActive, cancellationToken);

            if (actionType == null)
                throw new InvalidOperationException($"Tipo de acción {actionCode} no encontrado");

            // 4. Buscar StepInstance actual
            var currentStepInstance = await _context.TramiteStepInstances
                .Include(s => s.StepDefinition)
                .FirstOrDefaultAsync(s => s.TramiteId == tramiteId && s.StepDefinitionId == tramite.CurrentStepDefinitionId, cancellationToken);

            if (currentStepInstance == null)
                throw new InvalidOperationException($"StepInstance actual no encontrado para trámite {tramiteId}");

            // 5. Buscar transición
            var transition = await _context.WorkflowTransitions
                .Include(t => t.ToStepDefinition)
                .ThenInclude(s => s.Area)
                .FirstOrDefaultAsync(t =>
                    t.WorkflowDefinitionId == tramite.WorkflowDefinitionId &&
                    t.FromStepDefinitionId == tramite.CurrentStepDefinitionId &&
                    t.ActionTypeId == actionType.ActionTypeId, cancellationToken);

            // Si no hay transición definida, permitir ejecución básica de acción
            bool hasTransition = transition != null;

            // 6. Cerrar StepInstance actual
            currentStepInstance.EndedAt = DateTime.UtcNow;
            currentStepInstance.OutcomeActionTypeId = actionType.ActionTypeId;
            currentStepInstance.ClosedByUserId = performedByUserId;
            if (notes != null)
                currentStepInstance.Notes = notes;

            // 7. Completar Assignment actual
            var currentAssignment = await _context.TramiteAssignments
                .FirstOrDefaultAsync(a => a.StepInstanceId == currentStepInstance.StepInstanceId && a.Status == (byte)DomainEnums.AssignmentStatus.PENDIENTE, cancellationToken);

            if (currentAssignment != null)
            {
                currentAssignment.Status = (byte)DomainEnums.AssignmentStatus.COMPLETADA;
                currentAssignment.CompletedAt = DateTime.UtcNow;
            }

            // 8. Actualizar estado del Tramite según acción
            if (actionCode == ActionCodes.APROBAR)
            {
                // Si no hay transición o es paso final, marcar como finalizado
                if (!hasTransition || transition?.ToStepDefinition?.IsFinal == true)
                {
                    tramite.StatusId = (byte)DomainEnums.TramiteStatus.FINALIZADO;
                    tramite.ClosedAt = DateTime.UtcNow;
                }
                else
                {
                    // Si hay más pasos, mantener en proceso
                    tramite.StatusId = (byte)DomainEnums.TramiteStatus.EN_PROCESO;
                }
            }
            else if (actionCode == ActionCodes.RECHAZAR)
            {
                tramite.StatusId = (byte)DomainEnums.TramiteStatus.RECHAZADO;
                tramite.ClosedAt = DateTime.UtcNow;
            }
            else if (actionCode == ActionCodes.FINALIZAR)
            {
                tramite.StatusId = (byte)DomainEnums.TramiteStatus.FINALIZADO;
                tramite.ClosedAt = DateTime.UtcNow;
            }
            else if (actionCode == ActionCodes.SUBSANAR)
            {
                tramite.StatusId = (byte)DomainEnums.TramiteStatus.EN_SUBSANACION;
            }
            else if (actionCode == ActionCodes.DERIVAR)
            {
                // Mantener en proceso cuando se deriva
                tramite.StatusId = (byte)DomainEnums.TramiteStatus.EN_PROCESO;
            }

            // 9. Si hay ToStepDefinition, crear nuevo StepInstance y Assignment
            TramiteStepInstance? newStepInstance = null;
            if (hasTransition && transition!.ToStepDefinitionId != Guid.Empty && actionCode != ActionCodes.RECHAZAR && actionCode != ActionCodes.FINALIZAR)
            {
                var toStep = await _context.WorkflowStepDefinitions
                    .Include(s => s.Area)
                    .FirstOrDefaultAsync(s => s.StepDefinitionId == transition.ToStepDefinitionId, cancellationToken);

                if (toStep != null)
                {
                    // Crear nuevo StepInstance
                    newStepInstance = new TramiteStepInstance
                    {
                        StepInstanceId = Guid.NewGuid(),
                        TramiteId = tramite.TramiteId,
                        StepDefinitionId = toStep.StepDefinitionId,
                        AreaId = toAreaId ?? toStep.AreaId,
                        StartedAt = DateTime.UtcNow
                    };

                    _context.TramiteStepInstances.Add(newStepInstance);

                    // Actualizar Tramite
                    tramite.CurrentStepDefinitionId = toStep.StepDefinitionId;
                    tramite.CurrentAreaId = toAreaId ?? toStep.AreaId;
                    tramite.UpdatedAt = DateTime.UtcNow;

                    // Crear nueva Assignment
                    var newAssignment = new TramiteAssignment
                    {
                        AssignmentId = Guid.NewGuid(),
                        TramiteId = tramite.TramiteId,
                        StepInstanceId = newStepInstance.StepInstanceId,
                        AreaId = toAreaId ?? toStep.AreaId,
                        AssignedToUserId = assignedToUserId,
                        Status = (byte)DomainEnums.AssignmentStatus.PENDIENTE,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.TramiteAssignments.Add(newAssignment);
                }
            }
            else if (!hasTransition && actionCode == ActionCodes.DERIVAR && toAreaId.HasValue)
            {
                // Si no hay workflow pero es DERIVAR con área destino, crear assignment simple
                var newAssignment = new TramiteAssignment
                {
                    AssignmentId = Guid.NewGuid(),
                    TramiteId = tramite.TramiteId,
                    StepInstanceId = currentStepInstance.StepInstanceId,
                    AreaId = toAreaId.Value,
                    AssignedToUserId = assignedToUserId,
                    Status = (byte)DomainEnums.AssignmentStatus.PENDIENTE,
                    CreatedAt = DateTime.UtcNow
                };

                _context.TramiteAssignments.Add(newAssignment);
                tramite.CurrentAreaId = toAreaId.Value;
                tramite.UpdatedAt = DateTime.UtcNow;
            }

            // 10. Registrar TramiteAction
            var tramiteAction = new TramiteAction
            {
                ActionId = Guid.NewGuid(),
                TramiteId = tramite.TramiteId,
                FromStepInstanceId = currentStepInstance.StepInstanceId,
                ToStepInstanceId = newStepInstance?.StepInstanceId,
                ActionTypeId = actionType.ActionTypeId,
                PerformedByUserId = performedByUserId,
                PerformedAt = DateTime.UtcNow,
                Notes = notes,
                PublicNotes = publicNotes
            };

            _context.TramiteActions.Add(tramiteAction);

            // 11. Crear Notifications
            // Para el Applicant
            var applicantNotification = new Notification
            {
                NotificationId = Guid.NewGuid(),
                UserId = tramite.ApplicantUserId,
                TramiteId = tramite.TramiteId,
                Title = $"Trámite {tramite.TicketCode} - {actionType.Name}",
                Body = publicNotes ?? $"Se realizó la acción {actionType.Name} en su trámite",
                IsRead = false,
                CreatedAt = DateTime.UtcNow
            };

            _context.Notifications.Add(applicantNotification);

            // Para usuarios del área destino (si hay nuevo step)
            if (newStepInstance != null)
            {
                var areaUsers = await _context.UserAreas
                    .Where(ua => ua.AreaId == newStepInstance.AreaId && ua.IsActive)
                    .Select(ua => ua.UserId)
                    .ToListAsync(cancellationToken);

                foreach (var userId in areaUsers)
                {
                    var notification = new Notification
                    {
                        NotificationId = Guid.NewGuid(),
                        UserId = userId,
                        TramiteId = tramite.TramiteId,
                        Title = $"Nuevo trámite asignado - {tramite.TicketCode}",
                        Body = $"Se le asignó el trámite {tramite.Title}",
                        IsRead = false,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Notifications.Add(notification);
                }
            }

            // 12. Guardar cambios
            await _context.SaveChangesAsync(cancellationToken);
            await transaction.CommitAsync(cancellationToken);

            // 13. Emitir SignalR events
            var currentAreaName = tramite.CurrentArea?.Name ?? "N/A";

            await _notificationService.NotifyTramiteUpdatedAsync(
                tramite.TramiteId,
                tramite.TicketCode,
                tramite.StatusId,
                tramite.CurrentAreaId,
                currentAreaName,
                actionCode,
                cancellationToken);

            _logger.LogInformation("Acción {ActionCode} ejecutada en trámite {TicketCode}", actionCode, tramite.TicketCode);
        }
        catch (Exception ex)
        {
            await transaction.RollbackAsync(cancellationToken);
            _logger.LogError(ex, "Error al ejecutar acción {ActionCode} en trámite {TramiteId}", actionCode, tramiteId);
            throw;
        }
    }

    /// <summary>
    /// Obtiene o crea un workflow y step definition por defecto para tipos de trámite sin workflow
    /// </summary>
    private async Task<WorkflowStepDefinition> GetOrCreateDefaultStepDefinitionAsync(
        Guid tramiteTypeId, 
        Guid areaId, 
        CancellationToken cancellationToken)
    {
        // Buscar si ya existe un workflow por defecto para este tipo de trámite
        var existingWorkflow = await _context.WorkflowDefinitions
            .Include(w => w.WorkflowStepDefinitions)
            .Where(w => w.TramiteTypeId == tramiteTypeId && w.IsActive)
            .FirstOrDefaultAsync(cancellationToken);

        if (existingWorkflow != null && existingWorkflow.WorkflowStepDefinitions.Any())
        {
            return existingWorkflow.WorkflowStepDefinitions.OrderBy(s => s.SortOrder).First();
        }

        // Crear un workflow básico
        var workflow = new WorkflowDefinition
        {
            WorkflowDefinitionId = Guid.NewGuid(),
            TramiteTypeId = tramiteTypeId,
            Version = 1,
            Name = "Workflow Automático",
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.WorkflowDefinitions.Add(workflow);

        // Crear step inicial
        var initialStep = new WorkflowStepDefinition
        {
            StepDefinitionId = Guid.NewGuid(),
            WorkflowDefinitionId = workflow.WorkflowDefinitionId,
            StepCode = "RECEPCION",
            StepName = "Recepción",
            AreaId = areaId,
            SortOrder = 1,
            IsInitial = true,
            IsFinal = false
        };

        _context.WorkflowStepDefinitions.Add(initialStep);

        // Crear step final
        var finalStep = new WorkflowStepDefinition
        {
            StepDefinitionId = Guid.NewGuid(),
            WorkflowDefinitionId = workflow.WorkflowDefinitionId,
            StepCode = "RESOLUCION",
            StepName = "Resolución",
            AreaId = areaId,
            SortOrder = 2,
            IsInitial = false,
            IsFinal = true
        };

        _context.WorkflowStepDefinitions.Add(finalStep);

        // Actualizar TramiteType con el nuevo workflow
        var tramiteType = await _context.TramiteTypes.FindAsync(new object[] { tramiteTypeId }, cancellationToken);
        if (tramiteType != null)
        {
            tramiteType.CurrentWorkflowDefinitionId = workflow.WorkflowDefinitionId;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return initialStep;
    }
}

