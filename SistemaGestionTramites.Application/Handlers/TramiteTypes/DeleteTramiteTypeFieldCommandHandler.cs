using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class DeleteTramiteTypeFieldCommandHandler : IRequestHandler<DeleteTramiteTypeFieldCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<DeleteTramiteTypeFieldCommandHandler> _logger;

    public DeleteTramiteTypeFieldCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<DeleteTramiteTypeFieldCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteTramiteTypeFieldCommand request, CancellationToken cancellationToken)
    {
        var field = await _context.TramiteTypeFields
            .FirstOrDefaultAsync(f => f.TramiteTypeFieldId == request.FieldId && 
                                     f.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (field == null)
            throw new InvalidOperationException($"Campo {request.FieldId} no encontrado en el tipo de trámite {request.TramiteTypeId}");

        // Validar que no esté en uso en trámites
        var inUse = await _context.TramiteFieldValues
            .AnyAsync(v => v.FieldKey == field.FieldKey && 
                          v.Tramite.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (inUse)
            throw new InvalidOperationException($"No se puede eliminar el campo porque está en uso en trámites existentes");

        _context.TramiteTypeFields.Remove(field);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

