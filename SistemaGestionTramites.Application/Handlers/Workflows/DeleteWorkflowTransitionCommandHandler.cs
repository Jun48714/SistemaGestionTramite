using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class DeleteWorkflowTransitionCommandHandler : IRequestHandler<DeleteWorkflowTransitionCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<DeleteWorkflowTransitionCommandHandler> _logger;

    public DeleteWorkflowTransitionCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<DeleteWorkflowTransitionCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        var transition = await _context.WorkflowTransitions
            .FirstOrDefaultAsync(t => t.TransitionId == request.TransitionId && 
                                     t.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (transition == null)
            throw new InvalidOperationException($"Transición {request.TransitionId} no encontrada en el workflow {request.WorkflowDefinitionId}");

        _context.WorkflowTransitions.Remove(transition);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
