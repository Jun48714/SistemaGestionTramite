using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class GetTramiteByIdQueryHandler : IRequestHandler<GetTramiteByIdQuery, TramiteResponse?>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetTramiteByIdQueryHandler> _logger;

    public GetTramiteByIdQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetTramiteByIdQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TramiteResponse?> Handle(GetTramiteByIdQuery request, CancellationToken cancellationToken)
    {
        var tramite = await _context.Tramites
            .Include(t => t.TramiteType)
            .Include(t => t.ApplicantUser)
            .Include(t => t.Status)
            .Include(t => t.CurrentArea)
            .FirstOrDefaultAsync(t => t.TramiteId == request.TramiteId, cancellationToken);

        if (tramite == null)
            return null;

        return _mapper.Map<TramiteResponse>(tramite);
    }
}

