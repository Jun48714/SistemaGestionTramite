using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands;
using DomainEnums = SistemaGestionTramites.Domain.Enums;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class CancelTramiteCommandHandler : IRequestHandler<CancelTramiteCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<CancelTramiteCommandHandler> _logger;

    public CancelTramiteCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<CancelTramiteCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(CancelTramiteCommand request, CancellationToken cancellationToken)
    {
        var tramite = await _context.Tramites
            .FirstOrDefaultAsync(t => t.TramiteId == request.TramiteId, cancellationToken);

        if (tramite == null)
            throw new InvalidOperationException($"Trámite {request.TramiteId} no encontrado");

        // Validar que no esté ya cerrado o cancelado
        if (tramite.ClosedAt != null)
            throw new InvalidOperationException("No se puede cancelar un trámite que ya está cerrado");

        if (tramite.StatusId == (byte)DomainEnums.TramiteStatus.CANCELADO)
            throw new InvalidOperationException("El trámite ya está cancelado");

        // Actualizar estado
        tramite.StatusId = (byte)DomainEnums.TramiteStatus.CANCELADO;
        tramite.ClosedAt = DateTime.UtcNow;
        tramite.UpdatedAt = DateTime.UtcNow;

        // Cerrar step instance actual si existe
        if (tramite.CurrentStepDefinitionId != null)
        {
            var currentStepInstance = await _context.TramiteStepInstances
                .FirstOrDefaultAsync(s => s.TramiteId == request.TramiteId && 
                                          s.StepDefinitionId == tramite.CurrentStepDefinitionId && 
                                          s.EndedAt == null, cancellationToken);

            if (currentStepInstance != null)
            {
                currentStepInstance.EndedAt = DateTime.UtcNow;
                currentStepInstance.ClosedByUserId = request.CancelledByUserId;
            }
        }

        // Completar assignments pendientes
        var pendingAssignments = await _context.TramiteAssignments
            .Where(a => a.TramiteId == request.TramiteId && 
                       (a.Status == (byte)DomainEnums.AssignmentStatus.PENDIENTE || 
                        a.Status == (byte)DomainEnums.AssignmentStatus.EN_ATENCION))
            .ToListAsync(cancellationToken);

        foreach (var assignment in pendingAssignments)
        {
            assignment.Status = (byte)DomainEnums.AssignmentStatus.ANULADA;
            assignment.CompletedAt = DateTime.UtcNow;
        }

        // Obtener ActionType para CANCELAR
        var cancelActionType = await _context.ActionTypes
            .FirstOrDefaultAsync(a => a.Code == "CANCELAR" || a.Code == "CANCEL", cancellationToken);

        if (cancelActionType != null)
        {
            // Registrar TramiteAction
            var action = new TramiteAction
            {
                ActionId = Guid.NewGuid(),
                TramiteId = request.TramiteId,
                ActionTypeId = cancelActionType.ActionTypeId,
                PerformedByUserId = request.CancelledByUserId,
                PerformedAt = DateTime.UtcNow,
                PublicNotes = request.Reason ?? "Trámite cancelado por el solicitante"
            };

            _context.TramiteActions.Add(action);
        }

        await _context.SaveChangesAsync(cancellationToken);

        _logger.LogInformation("Trámite {TramiteId} cancelado por usuario {UserId}", request.TramiteId, request.CancelledByUserId);

        return Unit.Value;
    }
}

