using MediatR;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands;
using SistemaGestionTramites.Domain.Interfaces;

namespace SistemaGestionTramites.Application.Handlers;

public class PerformTramiteActionCommandHandler : IRequestHandler<PerformTramiteActionCommand, Unit>
{
    private readonly IWorkflowEngineService _workflowEngine;
    private readonly ILogger<PerformTramiteActionCommandHandler> _logger;

    public PerformTramiteActionCommandHandler(
        IWorkflowEngineService workflowEngine,
        ILogger<PerformTramiteActionCommandHandler> logger)
    {
        _workflowEngine = workflowEngine;
        _logger = logger;
    }

    public async Task<Unit> Handle(PerformTramiteActionCommand request, CancellationToken cancellationToken)
    {
        await _workflowEngine.PerformActionAsync(
            request.TramiteId,
            request.ActionCode,
            request.PerformedByUserId,
            request.Notes,
            request.PublicNotes,
            request.ToAreaId,
            request.AssignedToUserId,
            cancellationToken);

        return Unit.Value;
    }
}

