using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class DeleteRequiredDocumentCommandHandler : IRequestHandler<DeleteRequiredDocumentCommand, Unit>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<DeleteRequiredDocumentCommandHandler> _logger;

    public DeleteRequiredDocumentCommandHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<DeleteRequiredDocumentCommandHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<Unit> Handle(DeleteRequiredDocumentCommand request, CancellationToken cancellationToken)
    {
        var requiredDoc = await _context.TramiteTypeRequiredDocuments
            .FirstOrDefaultAsync(rd => rd.RequiredDocId == request.RequiredDocId && 
                                       rd.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (requiredDoc == null)
            throw new InvalidOperationException($"Documento requerido {request.RequiredDocId} no encontrado en el tipo de trámite {request.TramiteTypeId}");

        _context.TramiteTypeRequiredDocuments.Remove(requiredDoc);
        await _context.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}

