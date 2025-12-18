using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class GetTramiteDocumentsQueryHandler : IRequestHandler<GetTramiteDocumentsQuery, List<TramiteDocumentDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetTramiteDocumentsQueryHandler> _logger;

    public GetTramiteDocumentsQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetTramiteDocumentsQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<TramiteDocumentDto>> Handle(GetTramiteDocumentsQuery request, CancellationToken cancellationToken)
    {
        var documents = await _context.TramiteDocuments
            .Include(d => d.DocumentType)
            .Include(d => d.UploadedByUser)
            .Where(d => d.TramiteId == request.TramiteId)
            .OrderByDescending(d => d.UploadedAt)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<TramiteDocumentDto>>(documents);
    }
}

