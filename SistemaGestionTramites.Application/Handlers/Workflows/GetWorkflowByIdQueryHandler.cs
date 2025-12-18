using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Workflows;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class GetWorkflowByIdQueryHandler : IRequestHandler<GetWorkflowByIdQuery, WorkflowDefinitionDto?>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetWorkflowByIdQueryHandler> _logger;

    public GetWorkflowByIdQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetWorkflowByIdQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<WorkflowDefinitionDto?> Handle(GetWorkflowByIdQuery request, CancellationToken cancellationToken)
    {
        var workflow = await _context.WorkflowDefinitions
            .Include(w => w.TramiteType)
            .Include(w => w.CreatedByUser)
            .Include(w => w.WorkflowStepDefinitions)
            .ThenInclude(s => s.Area)
            .Include(w => w.WorkflowTransitions)
            .ThenInclude(t => t.FromStepDefinition)
            .Include(w => w.WorkflowTransitions)
            .ThenInclude(t => t.ToStepDefinition)
            .Include(w => w.WorkflowTransitions)
            .ThenInclude(t => t.ActionType)
            .FirstOrDefaultAsync(w => w.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (workflow == null)
            return null;

        return _mapper.Map<WorkflowDefinitionDto>(workflow);
    }
}
