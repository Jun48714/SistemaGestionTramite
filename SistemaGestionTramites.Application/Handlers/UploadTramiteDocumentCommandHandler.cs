using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Domain.Interfaces;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class UploadTramiteDocumentCommandHandler : IRequestHandler<UploadTramiteDocumentCommand, TramiteDocumentDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IFileStorage _fileStorage;
    private readonly IMapper _mapper;
    private readonly ILogger<UploadTramiteDocumentCommandHandler> _logger;

    public UploadTramiteDocumentCommandHandler(
        SistemaGestionTramitesDbContext context,
        IFileStorage fileStorage,
        IMapper mapper,
        ILogger<UploadTramiteDocumentCommandHandler> logger)
    {
        _context = context;
        _fileStorage = fileStorage;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TramiteDocumentDto> Handle(UploadTramiteDocumentCommand request, CancellationToken cancellationToken)
    {
        // Validar que el trámite existe
        var tramite = await _context.Tramites
            .FirstOrDefaultAsync(t => t.TramiteId == request.TramiteId, cancellationToken);

        if (tramite == null)
            throw new InvalidOperationException($"Trámite {request.TramiteId} no encontrado");

        // Validar DocumentType
        var documentType = await _context.DocumentTypes
            .FirstOrDefaultAsync(dt => dt.DocumentTypeId == request.DocumentTypeId && dt.IsActive, cancellationToken);

        if (documentType == null)
            throw new InvalidOperationException($"Tipo de documento {request.DocumentTypeId} no encontrado o inactivo");

        // Obtener StepInstance actual para asociar el documento
        var currentStepInstance = await _context.TramiteStepInstances
            .Where(s => s.TramiteId == request.TramiteId && s.EndedAt == null)
            .OrderByDescending(s => s.StartedAt)
            .FirstOrDefaultAsync(cancellationToken);

        if (currentStepInstance == null)
            throw new InvalidOperationException($"No hay step instance activo para el trámite {request.TramiteId}");

        var documentId = Guid.NewGuid();
        
        // Guardar archivo
        var (storagePath, sha256Hash) = await _fileStorage.SaveFileAsync(
            request.TramiteId,
            documentId,
            request.FileName,
            request.FileStream,
            cancellationToken);

        // Crear TramiteDocument
        var document = new TramiteDocument
        {
            DocumentId = documentId,
            TramiteId = request.TramiteId,
            StepInstanceId = currentStepInstance.StepInstanceId,
            DocumentTypeId = request.DocumentTypeId,
            FileName = request.FileName,
            StoragePath = storagePath,
            ContentType = request.ContentType,
            FileSizeBytes = request.FileSizeBytes,
            StorageProvider = "Local",
            Sha256 = sha256Hash,
            VersionNo = 1,
            IsCurrent = true,
            Notes = request.Notes,
            UploadedAt = DateTime.UtcNow,
            UploadedByUserId = request.UploadedByUserId
        };

        _context.TramiteDocuments.Add(document);
        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(document)
            .Reference(d => d.DocumentType)
            .LoadAsync(cancellationToken);

        await _context.Entry(document)
            .Reference(d => d.UploadedByUser)
            .LoadAsync(cancellationToken);

        return _mapper.Map<TramiteDocumentDto>(document);
    }
}

