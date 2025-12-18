using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.TramiteTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class GetTramiteTypesQueryHandler : IRequestHandler<GetTramiteTypesQuery, List<TramiteTypeDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetTramiteTypesQueryHandler> _logger;

    public GetTramiteTypesQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetTramiteTypesQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<TramiteTypeDto>> Handle(GetTramiteTypesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.TramiteTypes
            .Include(t => t.Category)
            .Include(t => t.InitialArea)
            .Include(t => t.TramiteTypeFields)
            .Include(t => t.TramiteTypeRequiredDocuments)
            .ThenInclude(rd => rd.DocumentType)
            .AsQueryable();

        if (request.IsActive.HasValue)
        {
            query = query.Where(tt => tt.IsActive == request.IsActive.Value);
        }

        var tramiteTypes = await query
            .OrderBy(tt => tt.Name)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<TramiteTypeDto>>(tramiteTypes);
    }
}
