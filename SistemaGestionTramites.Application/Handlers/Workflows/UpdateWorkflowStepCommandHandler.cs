using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class UpdateWorkflowStepCommandHandler : IRequestHandler<UpdateWorkflowStepCommand, WorkflowStepDefinitionDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateWorkflowStepCommandHandler> _logger;

    public UpdateWorkflowStepCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<UpdateWorkflowStepCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<WorkflowStepDefinitionDto> Handle(UpdateWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        var step = await _context.WorkflowStepDefinitions
            .FirstOrDefaultAsync(s => s.StepDefinitionId == request.StepDefinitionId && s.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (step == null)
            throw new InvalidOperationException($"Step {request.StepDefinitionId} no encontrado en el workflow {request.WorkflowDefinitionId}");

        // Validar que el área existe
        var areaExists = await _context.Areas
            .AnyAsync(a => a.AreaId == request.AreaId && a.IsActive, cancellationToken);

        if (!areaExists)
            throw new InvalidOperationException($"Área {request.AreaId} no encontrada o inactiva");

        // Validar que el StepCode no esté duplicado
        var codeExists = await _context.WorkflowStepDefinitions
            .AnyAsync(s => s.WorkflowDefinitionId == request.WorkflowDefinitionId && 
                          s.StepCode == request.StepCode && 
                          s.StepDefinitionId != request.StepDefinitionId, cancellationToken);

        if (codeExists)
            throw new InvalidOperationException($"Ya existe otro step con el código {request.StepCode} en este workflow");

        // Si se marca como inicial, desmarcar otros
        if (request.IsInitial)
        {
            var otherInitials = await _context.WorkflowStepDefinitions
                .Where(s => s.WorkflowDefinitionId == request.WorkflowDefinitionId && 
                           s.IsInitial && 
                           s.StepDefinitionId != request.StepDefinitionId)
                .ToListAsync(cancellationToken);

            foreach (var other in otherInitials)
            {
                other.IsInitial = false;
            }
        }

        step.StepCode = request.StepCode;
        step.StepName = request.StepName;
        step.AreaId = request.AreaId;
        step.SortOrder = request.SortOrder;
        step.IsInitial = request.IsInitial;
        step.IsFinal = request.IsFinal;
        step.SlaHours = request.SlaHours;

        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(step)
            .Reference(s => s.Area)
            .LoadAsync(cancellationToken);

        return _mapper.Map<WorkflowStepDefinitionDto>(step);
    }
}
