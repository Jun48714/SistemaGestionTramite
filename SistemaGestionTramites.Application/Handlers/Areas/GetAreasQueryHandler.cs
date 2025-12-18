using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Areas;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Areas;

public class GetAreasQueryHandler : IRequestHandler<GetAreasQuery, List<AreaDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetAreasQueryHandler> _logger;

    public GetAreasQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetAreasQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<AreaDto>> Handle(GetAreasQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Areas
            .Include(a => a.ParentArea)
            .AsQueryable();

        if (request.IsActive.HasValue)
        {
            query = query.Where(a => a.IsActive == request.IsActive.Value);
        }

        var areas = await query
            .OrderBy(a => a.Name)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<AreaDto>>(areas);
    }
}
