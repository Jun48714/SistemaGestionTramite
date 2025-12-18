using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class GetMyTramitesQueryHandler : IRequestHandler<GetMyTramitesQuery, PagedResponse<TramiteResponse>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetMyTramitesQueryHandler> _logger;

    public GetMyTramitesQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetMyTramitesQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<PagedResponse<TramiteResponse>> Handle(GetMyTramitesQuery request, CancellationToken cancellationToken)
    {
        var query = _context.Tramites
            .Include(t => t.TramiteType)
            .Include(t => t.Status)
            .Include(t => t.CurrentArea)
            .Where(t => t.ApplicantUserId == request.UserId);

        var total = await query.CountAsync(cancellationToken);

        var tramites = await query
            .OrderByDescending(t => t.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var items = _mapper.Map<List<TramiteResponse>>(tramites);

        return new PagedResponse<TramiteResponse>
        {
            Page = request.Page,
            PageSize = request.PageSize,
            Total = total,
            Items = items
        };
    }
}
