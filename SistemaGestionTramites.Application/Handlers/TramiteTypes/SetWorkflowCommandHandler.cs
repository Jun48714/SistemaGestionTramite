using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class SetWorkflowCommandHandler : IRequestHandler<SetWorkflowCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<SetWorkflowCommandHandler> _logger;

    public SetWorkflowCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<SetWorkflowCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(SetWorkflowCommand request, CancellationToken cancellationToken)
    {
        var tramiteType = await _context.TramiteTypes
            .FirstOrDefaultAsync(tt => tt.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (tramiteType == null)
            throw new InvalidOperationException($"Tipo de trámite {request.TramiteTypeId} no encontrado");

        // Validar que el workflow existe y pertenece al tipo de trámite
        var workflow = await _context.WorkflowDefinitions
            .FirstOrDefaultAsync(w => w.WorkflowDefinitionId == request.WorkflowDefinitionId && 
                                      w.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (workflow == null)
            throw new InvalidOperationException($"Workflow {request.WorkflowDefinitionId} no encontrado o no pertenece al tipo de trámite {request.TramiteTypeId}");

        // Validar que el workflow esté activo
        if (!workflow.IsActive)
            throw new InvalidOperationException($"El workflow {request.WorkflowDefinitionId} no está activo");

        tramiteType.CurrentWorkflowDefinitionId = request.WorkflowDefinitionId;
        tramiteType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
