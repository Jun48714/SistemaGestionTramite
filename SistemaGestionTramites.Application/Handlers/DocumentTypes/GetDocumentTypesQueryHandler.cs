using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.DocumentTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.DocumentTypes;

public class GetDocumentTypesQueryHandler : IRequestHandler<GetDocumentTypesQuery, List<DocumentTypeDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetDocumentTypesQueryHandler> _logger;

    public GetDocumentTypesQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetDocumentTypesQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<DocumentTypeDto>> Handle(GetDocumentTypesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.DocumentTypes.AsQueryable();

        if (request.IsActive.HasValue)
        {
            query = query.Where(dt => dt.IsActive == request.IsActive.Value);
        }

        var documentTypes = await query
            .OrderBy(dt => dt.Name)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<DocumentTypeDto>>(documentTypes);
    }
}
