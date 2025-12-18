using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class DeleteTramiteTypeCommandHandler : IRequestHandler<DeleteTramiteTypeCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<DeleteTramiteTypeCommandHandler> _logger;

    public DeleteTramiteTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<DeleteTramiteTypeCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteTramiteTypeCommand request, CancellationToken cancellationToken)
    {
        var tramiteType = await _context.TramiteTypes
            .FirstOrDefaultAsync(tt => tt.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (tramiteType == null)
            throw new InvalidOperationException($"Tipo de trámite {request.TramiteTypeId} no encontrado");

        // Validar que no tenga trámites asociados
        var hasTramites = await _context.Tramites
            .AnyAsync(t => t.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (hasTramites)
            throw new InvalidOperationException($"No se puede eliminar el tipo de trámite porque tiene trámites asociados");

        _context.TramiteTypes.Remove(tramiteType);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
