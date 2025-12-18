using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class GetTramiteByTicketPublicQueryHandler : IRequestHandler<GetTramiteByTicketPublicQuery, TrackingPublicResponse?>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetTramiteByTicketPublicQueryHandler> _logger;

    public GetTramiteByTicketPublicQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetTramiteByTicketPublicQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TrackingPublicResponse?> Handle(GetTramiteByTicketPublicQuery request, CancellationToken cancellationToken)
    {
        var tramite = await _context.Tramites
            .Include(t => t.Status)
            .Include(t => t.CurrentArea)
            .Include(t => t.TramiteActions.Where(a => a.PublicNotes != null))
            .ThenInclude(a => a.ActionType)
            .FirstOrDefaultAsync(t => t.TicketCode == request.TicketCode, cancellationToken);

        if (tramite == null)
            return null;

        return _mapper.Map<TrackingPublicResponse>(tramite);
    }
}
