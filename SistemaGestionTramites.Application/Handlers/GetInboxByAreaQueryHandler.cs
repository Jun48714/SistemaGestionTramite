using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Domain.Enums;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class GetInboxByAreaQueryHandler : IRequestHandler<GetInboxByAreaQuery, PagedResponse<InboxItemResponse>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<GetInboxByAreaQueryHandler> _logger;

    public GetInboxByAreaQueryHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<GetInboxByAreaQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResponse<InboxItemResponse>> Handle(GetInboxByAreaQuery request, CancellationToken cancellationToken)
    {
        var query = _context.TramiteAssignments
            .Include(a => a.Tramite)
            .ThenInclude(t => t.TramiteType)
            .Include(a => a.Tramite)
            .ThenInclude(t => t.ApplicantUser)
            .Include(a => a.Tramite)
            .ThenInclude(t => t.Status)
            .Include(a => a.Tramite)
            .ThenInclude(t => t.CurrentArea)
            .Include(a => a.AssignedToUser)
            .Include(a => a.StepInstance)
            .ThenInclude(s => s.StepDefinition)
            .Where(a => a.AreaId == request.AreaId);

        // Filtrar por status del trámite si se proporciona
        if (request.Status.HasValue)
        {
            query = query.Where(a => a.Tramite.StatusId == request.Status.Value);
        }

        var total = await query.CountAsync(cancellationToken);

        var assignments = await query
            .OrderByDescending(a => a.CreatedAt)
            .Skip((request.Page - 1) * request.PageSize)
            .Take(request.PageSize)
            .ToListAsync(cancellationToken);

        var items = assignments.Select(a => new InboxItemResponse
        {
            AssignmentId = a.AssignmentId,
            TramiteId = a.TramiteId,
            TicketCode = a.Tramite.TicketCode,
            Title = a.Tramite.Title,
            Priority = a.Tramite.Priority,
            StatusId = a.Tramite.StatusId,
            StatusName = a.Tramite.Status.Name,
            TramiteTypeName = a.Tramite.TramiteType.Name,
            CurrentAreaName = a.Tramite.CurrentArea != null ? a.Tramite.CurrentArea.Name : null,
            AssignedToUserName = a.AssignedToUser != null ? a.AssignedToUser.FullName : null,
            AssignmentStatusId = a.Status,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.Tramite.UpdatedAt,
            StepName = a.StepInstance.StepDefinition.StepName,
            ApplicantName = a.Tramite.ApplicantUser.FullName
        }).ToList();

        return new PagedResponse<InboxItemResponse>
        {
            Page = request.Page,
            PageSize = request.PageSize,
            Total = total,
            Items = items
        };
    }
}
