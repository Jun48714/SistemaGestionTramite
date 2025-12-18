using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class GetTramiteByTicketPrivateQueryHandler : IRequestHandler<GetTramiteByTicketPrivateQuery, TrackingPrivateResponse?>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetTramiteByTicketPrivateQueryHandler> _logger;

    public GetTramiteByTicketPrivateQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetTramiteByTicketPrivateQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TrackingPrivateResponse?> Handle(GetTramiteByTicketPrivateQuery request, CancellationToken cancellationToken)
    {
        var tramite = await _context.Tramites
            .Include(t => t.Status)
            .Include(t => t.CurrentArea)
            .Include(t => t.TramiteActions)
            .ThenInclude(a => a.ActionType)
            .Include(t => t.TramiteActions)
            .ThenInclude(a => a.PerformedByUser)
            .Include(t => t.TramiteAssignments)
            .ThenInclude(a => a.Area)
            .Include(t => t.TramiteStepInstances)
            .ThenInclude(s => s.StepDefinition)
            .Include(t => t.TramiteDocuments)
            .ThenInclude(d => d.DocumentType)
            .FirstOrDefaultAsync(t => t.TicketCode == request.TicketCode, cancellationToken);

        if (tramite == null)
            return null;

        return _mapper.Map<TrackingPrivateResponse>(tramite);
    }
}
