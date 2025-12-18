using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.ActionTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.ActionTypes;

public class DeleteActionTypeCommandHandler : IRequestHandler<DeleteActionTypeCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<DeleteActionTypeCommandHandler> _logger;

    public DeleteActionTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<DeleteActionTypeCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteActionTypeCommand request, CancellationToken cancellationToken)
    {
        var actionType = await _context.ActionTypes
            .FirstOrDefaultAsync(at => at.ActionTypeId == request.ActionTypeId, cancellationToken);

        if (actionType == null)
            throw new InvalidOperationException($"Tipo de acción {request.ActionTypeId} no encontrado");

        // Validar que no esté en uso en transiciones
        var inUse = await _context.WorkflowTransitions
            .AnyAsync(wt => wt.ActionTypeId == request.ActionTypeId, cancellationToken);

        if (inUse)
            throw new InvalidOperationException($"No se puede eliminar el tipo de acción porque está en uso en transiciones de workflows");

        _context.ActionTypes.Remove(actionType);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
