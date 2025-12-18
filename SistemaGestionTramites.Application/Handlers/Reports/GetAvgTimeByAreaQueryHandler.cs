using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Reports;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Reports;

public class GetAvgTimeByAreaQueryHandler : IRequestHandler<GetAvgTimeByAreaQuery, List<AvgTimeByAreaReportDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<GetAvgTimeByAreaQueryHandler> _logger;

    public GetAvgTimeByAreaQueryHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<GetAvgTimeByAreaQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<AvgTimeByAreaReportDto>> Handle(GetAvgTimeByAreaQuery request, CancellationToken cancellationToken)
    {
        // Primero obtener los datos en memoria para evitar problemas con GroupBy en EF Core
        var stepInstances = await _context.TramiteStepInstances
            .Include(s => s.Area)
            .Where(s => s.EndedAt != null)
            .Select(s => new
            {
                s.AreaId,
                AreaName = s.Area != null ? s.Area.Name : "Sin área",
                s.StartedAt,
                s.EndedAt
            })
            .ToListAsync(cancellationToken);

        var report = stepInstances
            .Where(s => s.EndedAt.HasValue)
            .GroupBy(s => new { s.AreaId, s.AreaName })
            .Select(g => new AvgTimeByAreaReportDto
            {
                AreaId = g.Key.AreaId,
                AreaName = g.Key.AreaName,
                AvgHours = g.Average(s => (s.EndedAt!.Value - s.StartedAt).TotalHours),
                CompletedCount = g.Count()
            })
            .OrderBy(r => r.AreaName)
            .ToList();

        return report;
    }
}

