using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Areas;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Areas;

public class DeleteAreaCommandHandler : IRequestHandler<DeleteAreaCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<DeleteAreaCommandHandler> _logger;

    public DeleteAreaCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<DeleteAreaCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteAreaCommand request, CancellationToken cancellationToken)
    {
        var area = await _context.Areas
            .Include(a => a.InverseParentArea)
            .FirstOrDefaultAsync(a => a.AreaId == request.AreaId, cancellationToken);

        if (area == null)
            throw new InvalidOperationException($"Área {request.AreaId} no encontrada");

        // Validar que no tenga áreas hijas
        if (area.InverseParentArea.Any())
            throw new InvalidOperationException($"No se puede eliminar el área porque tiene áreas hijas asociadas");

        // Validar que no esté en uso en workflows
        var inWorkflows = await _context.WorkflowStepDefinitions
            .AnyAsync(ws => ws.AreaId == request.AreaId, cancellationToken);

        if (inWorkflows)
            throw new InvalidOperationException($"No se puede eliminar el área porque está en uso en workflows");

        // Validar que no esté en uso en trámites activos
        var inActiveTramites = await _context.Tramites
            .AnyAsync(t => t.CurrentAreaId == request.AreaId && t.ClosedAt == null, cancellationToken);

        if (inActiveTramites)
            throw new InvalidOperationException($"No se puede eliminar el área porque tiene trámites activos asociados");

        _context.Areas.Remove(area);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
