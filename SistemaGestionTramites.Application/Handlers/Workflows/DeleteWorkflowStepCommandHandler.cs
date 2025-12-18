using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class DeleteWorkflowStepCommandHandler : IRequestHandler<DeleteWorkflowStepCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<DeleteWorkflowStepCommandHandler> _logger;

    public DeleteWorkflowStepCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<DeleteWorkflowStepCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        var step = await _context.WorkflowStepDefinitions
            .FirstOrDefaultAsync(s => s.StepDefinitionId == request.StepDefinitionId && s.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (step == null)
            throw new InvalidOperationException($"Step {request.StepDefinitionId} no encontrado en el workflow {request.WorkflowDefinitionId}");

        // Validar que no esté en uso en transiciones
        var inTransitions = await _context.WorkflowTransitions
            .AnyAsync(t => t.FromStepDefinitionId == request.StepDefinitionId || t.ToStepDefinitionId == request.StepDefinitionId, cancellationToken);

        if (inTransitions)
            throw new InvalidOperationException($"No se puede eliminar el step porque está en uso en transiciones");

        // Validar que no esté en uso en trámites activos
        var inActiveTramites = await _context.Tramites
            .AnyAsync(t => t.CurrentStepDefinitionId == request.StepDefinitionId && t.ClosedAt == null, cancellationToken);

        if (inActiveTramites)
            throw new InvalidOperationException($"No se puede eliminar el step porque está en uso en trámites activos");

        _context.WorkflowStepDefinitions.Remove(step);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
