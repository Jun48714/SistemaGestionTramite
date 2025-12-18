using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class UpdateRequiredDocumentCommandHandler : IRequestHandler<UpdateRequiredDocumentCommand, RequiredDocumentDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateRequiredDocumentCommandHandler> _logger;

    public UpdateRequiredDocumentCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<UpdateRequiredDocumentCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<RequiredDocumentDto> Handle(UpdateRequiredDocumentCommand request, CancellationToken cancellationToken)
    {
        var requiredDoc = await _context.TramiteTypeRequiredDocuments
            .FirstOrDefaultAsync(rd => rd.RequiredDocId == request.RequiredDocId && 
                                       rd.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (requiredDoc == null)
            throw new InvalidOperationException($"Documento requerido {request.RequiredDocId} no encontrado en el tipo de trámite {request.TramiteTypeId}");

        requiredDoc.IsRequired = request.IsRequired;
        requiredDoc.MinCount = request.MinCount;
        requiredDoc.MaxCount = request.MaxCount;

        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(requiredDoc)
            .Reference(rd => rd.DocumentType)
            .LoadAsync(cancellationToken);

        return _mapper.Map<RequiredDocumentDto>(requiredDoc);
    }
}

