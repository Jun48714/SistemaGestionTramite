using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class CreateWorkflowDefinitionCommandHandler : IRequestHandler<CreateWorkflowDefinitionCommand, WorkflowDefinitionDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateWorkflowDefinitionCommandHandler> _logger;

    public CreateWorkflowDefinitionCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<CreateWorkflowDefinitionCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<WorkflowDefinitionDto> Handle(CreateWorkflowDefinitionCommand request, CancellationToken cancellationToken)
    {
        // Validar que el TramiteType existe
        var tramiteTypeExists = await _context.TramiteTypes
            .AnyAsync(tt => tt.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (!tramiteTypeExists)
            throw new InvalidOperationException($"Tipo de trámite {request.TramiteTypeId} no encontrado");

        // Obtener la versión más alta para este tipo de trámite
        var maxVersion = await _context.WorkflowDefinitions
            .Where(w => w.TramiteTypeId == request.TramiteTypeId)
            .Select(w => (int?)w.Version)
            .MaxAsync(cancellationToken) ?? 0;

        var workflow = new WorkflowDefinition
        {
            WorkflowDefinitionId = Guid.NewGuid(),
            TramiteTypeId = request.TramiteTypeId,
            Version = maxVersion + 1,
            Name = request.Name,
            IsActive = false, // Se activa con ActivateWorkflowCommand
            CreatedAt = DateTime.UtcNow,
            CreatedByUserId = null // Se puede obtener del ICurrentUser si es necesario
        };

        _context.WorkflowDefinitions.Add(workflow);
        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(workflow)
            .Reference(w => w.TramiteType)
            .LoadAsync(cancellationToken);

        await _context.Entry(workflow)
            .Reference(w => w.CreatedByUser)
            .LoadAsync(cancellationToken);

        return _mapper.Map<WorkflowDefinitionDto>(workflow);
    }
}
