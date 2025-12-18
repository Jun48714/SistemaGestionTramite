using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Reports;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Reports;

public class GetTramitesByStatusQueryHandler : IRequestHandler<GetTramitesByStatusQuery, List<TramitesByStatusReportDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<GetTramitesByStatusQueryHandler> _logger;

    public GetTramitesByStatusQueryHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<GetTramitesByStatusQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<TramitesByStatusReportDto>> Handle(GetTramitesByStatusQuery request, CancellationToken cancellationToken)
    {
        var report = await _context.Tramites
            .Include(t => t.Status)
            .GroupBy(t => new { t.StatusId, t.Status.Name })
            .Select(g => new TramitesByStatusReportDto
            {
                StatusId = g.Key.StatusId,
                StatusName = g.Key.Name,
                Count = g.Count()
            })
            .OrderBy(r => r.StatusId)
            .ToListAsync(cancellationToken);

        return report;
    }
}

