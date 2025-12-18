using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class ActivateWorkflowCommandHandler : IRequestHandler<ActivateWorkflowCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<ActivateWorkflowCommandHandler> _logger;

    public ActivateWorkflowCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<ActivateWorkflowCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(ActivateWorkflowCommand request, CancellationToken cancellationToken)
    {
        var workflow = await _context.WorkflowDefinitions
            .Include(w => w.WorkflowStepDefinitions)
            .Include(w => w.WorkflowTransitions)
            .FirstOrDefaultAsync(w => w.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (workflow == null)
            throw new InvalidOperationException($"Workflow {request.WorkflowDefinitionId} no encontrado");

        // Validar que tenga al menos un step
        if (!workflow.WorkflowStepDefinitions.Any())
            throw new InvalidOperationException("El workflow debe tener al menos un step para ser activado");

        // Validar que tenga un step inicial
        var hasInitial = workflow.WorkflowStepDefinitions.Any(s => s.IsInitial);
        if (!hasInitial)
            throw new InvalidOperationException("El workflow debe tener un step inicial para ser activado");

        // Desactivar otros workflows del mismo tipo de trámite
        var otherWorkflows = await _context.WorkflowDefinitions
            .Where(w => w.TramiteTypeId == workflow.TramiteTypeId && 
                       w.WorkflowDefinitionId != request.WorkflowDefinitionId && 
                       w.IsActive)
            .ToListAsync(cancellationToken);

        foreach (var other in otherWorkflows)
        {
            other.IsActive = false;
        }

        // Activar este workflow
        workflow.IsActive = true;

        // Actualizar el CurrentWorkflowDefinitionId del TramiteType
        var tramiteType = await _context.TramiteTypes
            .FirstOrDefaultAsync(tt => tt.TramiteTypeId == workflow.TramiteTypeId, cancellationToken);

        if (tramiteType != null)
        {
            tramiteType.CurrentWorkflowDefinitionId = workflow.WorkflowDefinitionId;
            tramiteType.UpdatedAt = DateTime.UtcNow;
        }

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
