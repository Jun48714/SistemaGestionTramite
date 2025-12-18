using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.ActionTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.ActionTypes;

public class GetActionTypesQueryHandler : IRequestHandler<GetActionTypesQuery, List<ActionTypeDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetActionTypesQueryHandler> _logger;

    public GetActionTypesQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetActionTypesQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<ActionTypeDto>> Handle(GetActionTypesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.ActionTypes.AsQueryable();

        if (request.IsActive.HasValue)
        {
            query = query.Where(at => at.IsActive == request.IsActive.Value);
        }

        var actionTypes = await query
            .OrderBy(at => at.Name)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<ActionTypeDto>>(actionTypes);
    }
}
