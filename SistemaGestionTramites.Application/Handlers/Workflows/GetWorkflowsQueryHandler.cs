using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Workflows;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class GetWorkflowsQueryHandler : IRequestHandler<GetWorkflowsQuery, List<WorkflowDefinitionDto>>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetWorkflowsQueryHandler> _logger;

    public GetWorkflowsQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetWorkflowsQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<List<WorkflowDefinitionDto>> Handle(GetWorkflowsQuery request, CancellationToken cancellationToken)
    {
        var query = _context.WorkflowDefinitions
            .Include(w => w.TramiteType)
            .Include(w => w.CreatedByUser)
            .AsQueryable();

        if (request.TramiteTypeId.HasValue)
        {
            query = query.Where(w => w.TramiteTypeId == request.TramiteTypeId.Value);
        }

        var workflows = await query
            .OrderByDescending(w => w.Version)
            .ThenBy(w => w.Name)
            .ToListAsync(cancellationToken);

        return _mapper.Map<List<WorkflowDefinitionDto>>(workflows);
    }
}
