using AutoMapper;
using MediatR;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Domain.Interfaces;

namespace SistemaGestionTramites.Application.Handlers;

public class CreateTramiteCommandHandler : IRequestHandler<CreateTramiteCommand, TramiteResponse>
{
    private readonly IWorkflowEngineService _workflowEngine;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateTramiteCommandHandler> _logger;

    public CreateTramiteCommandHandler(
        IWorkflowEngineService workflowEngine,
        IMapper mapper,
        ILogger<CreateTramiteCommandHandler> logger)
    {
        _workflowEngine = workflowEngine;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TramiteResponse> Handle(CreateTramiteCommand request, CancellationToken cancellationToken)
    {
        var tramiteId = await _workflowEngine.CreateTramiteAsync(
            request.TramiteTypeId,
            request.ApplicantUserId,
            request.Title,
            request.Description,
            request.Priority,
            request.Fields,
            cancellationToken);

        // El WorkflowEngineService ya creó el trámite completo
        // Por ahora retornamos una respuesta básica, el mapeo completo se hará con AutoMapper
        return new TramiteResponse
        {
            TramiteId = tramiteId,
            TicketCode = "TEMP", // Se obtendrá del tramite creado
            TramiteTypeId = request.TramiteTypeId,
            ApplicantUserId = request.ApplicantUserId,
            Title = request.Title,
            Description = request.Description,
            Priority = request.Priority,
            StatusId = 2, // EN_PROCESO
            CreatedAt = DateTime.UtcNow
        };
    }
}

