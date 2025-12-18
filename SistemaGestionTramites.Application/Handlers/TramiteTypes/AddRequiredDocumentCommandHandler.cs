using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class AddRequiredDocumentCommandHandler : IRequestHandler<AddRequiredDocumentCommand, RequiredDocumentDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<AddRequiredDocumentCommandHandler> _logger;

    public AddRequiredDocumentCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<AddRequiredDocumentCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<RequiredDocumentDto> Handle(AddRequiredDocumentCommand request, CancellationToken cancellationToken)
    {
        // Validar que el TramiteType existe
        var tramiteTypeExists = await _context.TramiteTypes
            .AnyAsync(tt => tt.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (!tramiteTypeExists)
            throw new InvalidOperationException($"Tipo de trámite {request.TramiteTypeId} no encontrado");

        // Validar que el DocumentType existe
        var documentTypeExists = await _context.DocumentTypes
            .AnyAsync(dt => dt.DocumentTypeId == request.DocumentTypeId && dt.IsActive, cancellationToken);

        if (!documentTypeExists)
            throw new InvalidOperationException($"Tipo de documento {request.DocumentTypeId} no encontrado o inactivo");

        // Validar que no esté duplicado
        var exists = await _context.TramiteTypeRequiredDocuments
            .AnyAsync(rd => rd.TramiteTypeId == request.TramiteTypeId && 
                           rd.DocumentTypeId == request.DocumentTypeId, cancellationToken);

        if (exists)
            throw new InvalidOperationException($"Ya existe un documento requerido con este tipo de documento para este tipo de trámite");

        var requiredDoc = new TramiteTypeRequiredDocument
        {
            RequiredDocId = Guid.NewGuid(),
            TramiteTypeId = request.TramiteTypeId,
            DocumentTypeId = request.DocumentTypeId,
            IsRequired = request.IsRequired,
            MinCount = request.MinCount,
            MaxCount = request.MaxCount
        };

        _context.TramiteTypeRequiredDocuments.Add(requiredDoc);
        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(requiredDoc)
            .Reference(rd => rd.DocumentType)
            .LoadAsync(cancellationToken);

        return _mapper.Map<RequiredDocumentDto>(requiredDoc);
    }
}

