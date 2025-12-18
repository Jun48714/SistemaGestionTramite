using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Domain.Interfaces;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class DownloadTramiteDocumentQueryHandler : IRequestHandler<DownloadTramiteDocumentQuery, (Stream Stream, string ContentType, string FileName)?>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IFileStorage _fileStorage;
    private readonly ILogger<DownloadTramiteDocumentQueryHandler> _logger;

    public DownloadTramiteDocumentQueryHandler(
        SistemaGestionTramitesDbContext context,
        IFileStorage fileStorage,
        ILogger<DownloadTramiteDocumentQueryHandler> logger)
    {
        _context = context;
        _fileStorage = fileStorage;
        _logger = logger;
    }

    public async Task<(Stream Stream, string ContentType, string FileName)?> Handle(DownloadTramiteDocumentQuery request, CancellationToken cancellationToken)
    {
        var document = await _context.TramiteDocuments
            .FirstOrDefaultAsync(d => d.DocumentId == request.DocumentId && d.TramiteId == request.TramiteId, cancellationToken);

        if (document == null)
            return null;

        try
        {
            var stream = await _fileStorage.GetFileAsync(document.StoragePath, cancellationToken);
            return (stream, document.ContentType, document.FileName);
        }
        catch (FileNotFoundException)
        {
            _logger.LogWarning("Archivo no encontrado en storage: {StoragePath}", document.StoragePath);
            return null;
        }
    }
}

