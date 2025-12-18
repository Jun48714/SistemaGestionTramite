using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.DocumentTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.DocumentTypes;

public class DeleteDocumentTypeCommandHandler : IRequestHandler<DeleteDocumentTypeCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<DeleteDocumentTypeCommandHandler> _logger;

    public DeleteDocumentTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<DeleteDocumentTypeCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        var documentType = await _context.DocumentTypes
            .FirstOrDefaultAsync(dt => dt.DocumentTypeId == request.DocumentTypeId, cancellationToken);

        if (documentType == null)
            throw new InvalidOperationException($"Tipo de documento {request.DocumentTypeId} no encontrado");

        // Validar que no esté en uso
        var inUse = await _context.TramiteDocuments
            .AnyAsync(td => td.DocumentTypeId == request.DocumentTypeId, cancellationToken);

        if (inUse)
            throw new InvalidOperationException($"No se puede eliminar el tipo de documento porque está en uso en documentos de trámites");

        _context.DocumentTypes.Remove(documentType);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
