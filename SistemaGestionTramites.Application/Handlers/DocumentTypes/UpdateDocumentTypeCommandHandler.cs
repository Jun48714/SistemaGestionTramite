using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.DocumentTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.DocumentTypes;

public class UpdateDocumentTypeCommandHandler : IRequestHandler<UpdateDocumentTypeCommand, DocumentTypeDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateDocumentTypeCommandHandler> _logger;

    public UpdateDocumentTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<UpdateDocumentTypeCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<DocumentTypeDto> Handle(UpdateDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        var documentType = await _context.DocumentTypes
            .FirstOrDefaultAsync(dt => dt.DocumentTypeId == request.DocumentTypeId, cancellationToken);

        if (documentType == null)
            throw new InvalidOperationException($"Tipo de documento {request.DocumentTypeId} no encontrado");

        var codeExists = await _context.DocumentTypes
            .AnyAsync(dt => dt.Code == request.Code && dt.DocumentTypeId != request.DocumentTypeId, cancellationToken);

        if (codeExists)
            throw new InvalidOperationException($"Ya existe otro tipo de documento con el código {request.Code}");

        documentType.Code = request.Code;
        documentType.Name = request.Name;
        documentType.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<DocumentTypeDto>(documentType);
    }
}
