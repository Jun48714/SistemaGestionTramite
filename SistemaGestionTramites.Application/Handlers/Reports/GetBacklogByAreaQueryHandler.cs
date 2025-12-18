using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Reports;
using SistemaGestionTramites.Domain.Enums;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Reports;

public class GetBacklogByAreaQueryHandler : IRequestHandler<GetBacklogByAreaQuery, List<BacklogByAreaReportDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<GetBacklogByAreaQueryHandler> _logger;

    public GetBacklogByAreaQueryHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<GetBacklogByAreaQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<List<BacklogByAreaReportDto>> Handle(GetBacklogByAreaQuery request, CancellationToken cancellationToken)
    {
        var backlog = await _context.TramiteAssignments
            .Include(a => a.Area)
            .Include(a => a.Tramite)
            .Where(a => a.Status == (byte)AssignmentStatus.PENDIENTE || a.Status == (byte)AssignmentStatus.EN_ATENCION)
            .GroupBy(a => new { a.AreaId, a.Area.Name })
            .Select(g => new BacklogByAreaReportDto
            {
                AreaId = g.Key.AreaId,
                AreaName = g.Key.Name,
                PendingCount = g.Count(a => a.Status == (byte)AssignmentStatus.PENDIENTE),
                InProgressCount = g.Count(a => a.Status == (byte)AssignmentStatus.EN_ATENCION),
                TotalCount = g.Count()
            })
            .OrderByDescending(r => r.TotalCount)
            .ToListAsync(cancellationToken);

        return backlog;
    }
}

