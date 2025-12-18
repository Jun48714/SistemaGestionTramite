using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries;
using SistemaGestionTramites.Domain.Enums;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers;

public class GetMyInboxQueryHandler : IRequestHandler<GetMyInboxQuery, PagedResponse<InboxItemResponse>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly ILogger<GetMyInboxQueryHandler> _logger;

    public GetMyInboxQueryHandler(
        SistemaGestionTramitesDbContext context,
        ILogger<GetMyInboxQueryHandler> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<PagedResponse<InboxItemResponse>> Handle(GetMyInboxQuery request, CancellationToken cancellationToken)
    {
        var query = _context.TramiteAssignments
            .Include(a => a.Tramite)
            .ThenInclude(t => t.TramiteType)
            .Include(a => a.Tramite)
            .ThenInclude(t => t.ApplicantUser)
            .Include(a => a.Tramite)
            .ThenInclude(t => t.Status)
            .Include(a => a.StepInstance)
            .ThenInclude(s => s.StepDefinition)
            .Include(a => a.Area)
            .Include(a => a.AssignedToUser)
            .Where(a => a.AssignedToUserId == request.UserId);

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
            TramiteTypeName = a.Tramite.TramiteType.Name,
            StatusId = a.Tramite.StatusId,
            StatusName = a.Tramite.Status.Name,
            Priority = a.Tramite.Priority,
            ApplicantName = a.Tramite.ApplicantUser.FullName,
            CurrentAreaName = a.Area?.Name,
            AssignedToUserName = a.AssignedToUser?.FullName,
            AssignmentStatusId = a.Status,
            StepName = a.StepInstance.StepDefinition.StepName,
            CreatedAt = a.CreatedAt,
            UpdatedAt = a.Tramite.UpdatedAt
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

