using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.DocumentTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.DocumentTypes;

public class CreateDocumentTypeCommandHandler : IRequestHandler<CreateDocumentTypeCommand, DocumentTypeDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateDocumentTypeCommandHandler> _logger;

    public CreateDocumentTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<CreateDocumentTypeCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<DocumentTypeDto> Handle(CreateDocumentTypeCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.DocumentTypes
            .AnyAsync(dt => dt.Code == request.Code, cancellationToken);

        if (exists)
            throw new InvalidOperationException($"Ya existe un tipo de documento con el código {request.Code}");

        var documentType = new DocumentType
        {
            DocumentTypeId = Guid.NewGuid(),
            Code = request.Code,
            Name = request.Name,
            IsActive = true
        };

        _context.DocumentTypes.Add(documentType);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<DocumentTypeDto>(documentType);
    }
}
