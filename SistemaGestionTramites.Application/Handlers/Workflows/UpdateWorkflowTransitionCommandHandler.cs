using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class UpdateWorkflowTransitionCommandHandler : IRequestHandler<UpdateWorkflowTransitionCommand, WorkflowTransitionDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateWorkflowTransitionCommandHandler> _logger;

    public UpdateWorkflowTransitionCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<UpdateWorkflowTransitionCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<WorkflowTransitionDto> Handle(UpdateWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        var transition = await _context.WorkflowTransitions
            .FirstOrDefaultAsync(t => t.TransitionId == request.TransitionId && 
                                     t.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (transition == null)
            throw new InvalidOperationException($"Transición {request.TransitionId} no encontrada en el workflow {request.WorkflowDefinitionId}");

        // Validar que los steps pertenecen al workflow
        var fromStep = await _context.WorkflowStepDefinitions
            .FirstOrDefaultAsync(s => s.StepDefinitionId == request.FromStepDefinitionId && 
                                     s.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (fromStep == null)
            throw new InvalidOperationException($"Step origen {request.FromStepDefinitionId} no encontrado en el workflow");

        var toStep = await _context.WorkflowStepDefinitions
            .FirstOrDefaultAsync(s => s.StepDefinitionId == request.ToStepDefinitionId && 
                                     s.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (toStep == null)
            throw new InvalidOperationException($"Step destino {request.ToStepDefinitionId} no encontrado en el workflow");

        // Validar que el ActionType existe
        var actionTypeExists = await _context.ActionTypes
            .AnyAsync(a => a.ActionTypeId == request.ActionTypeId && a.IsActive, cancellationToken);

        if (!actionTypeExists)
            throw new InvalidOperationException($"Tipo de acción {request.ActionTypeId} no encontrado o inactivo");

        // Validar que no exista otra transición con la misma combinación
        var duplicateExists = await _context.WorkflowTransitions
            .AnyAsync(t => t.WorkflowDefinitionId == request.WorkflowDefinitionId &&
                          t.FromStepDefinitionId == request.FromStepDefinitionId &&
                          t.ActionTypeId == request.ActionTypeId &&
                          t.TransitionId != request.TransitionId, cancellationToken);

        if (duplicateExists)
            throw new InvalidOperationException($"Ya existe otra transición desde el step {request.FromStepDefinitionId} con la acción {request.ActionTypeId}");

        transition.FromStepDefinitionId = request.FromStepDefinitionId;
        transition.ActionTypeId = request.ActionTypeId;
        transition.ToStepDefinitionId = request.ToStepDefinitionId;
        transition.ConditionJson = request.ConditionJson;

        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(transition)
            .Reference(t => t.FromStepDefinition)
            .LoadAsync(cancellationToken);

        await _context.Entry(transition)
            .Reference(t => t.ToStepDefinition)
            .LoadAsync(cancellationToken);

        await _context.Entry(transition)
            .Reference(t => t.ActionType)
            .LoadAsync(cancellationToken);

        return _mapper.Map<WorkflowTransitionDto>(transition);
    }
}
