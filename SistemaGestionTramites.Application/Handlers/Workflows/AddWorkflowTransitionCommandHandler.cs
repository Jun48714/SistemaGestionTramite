using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class AddWorkflowTransitionCommandHandler : IRequestHandler<AddWorkflowTransitionCommand, WorkflowTransitionDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<AddWorkflowTransitionCommandHandler> _logger;

    public AddWorkflowTransitionCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<AddWorkflowTransitionCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<WorkflowTransitionDto> Handle(AddWorkflowTransitionCommand request, CancellationToken cancellationToken)
    {
        // Validar que el workflow existe
        var workflow = await _context.WorkflowDefinitions
            .FirstOrDefaultAsync(w => w.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (workflow == null)
            throw new InvalidOperationException($"Workflow {request.WorkflowDefinitionId} no encontrado");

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

        // Validar que no exista ya esta transición
        var transitionExists = await _context.WorkflowTransitions
            .AnyAsync(t => t.WorkflowDefinitionId == request.WorkflowDefinitionId &&
                          t.FromStepDefinitionId == request.FromStepDefinitionId &&
                          t.ActionTypeId == request.ActionTypeId, cancellationToken);

        if (transitionExists)
            throw new InvalidOperationException($"Ya existe una transición desde el step {request.FromStepDefinitionId} con la acción {request.ActionTypeId}");

        var transition = new WorkflowTransition
        {
            TransitionId = Guid.NewGuid(),
            WorkflowDefinitionId = request.WorkflowDefinitionId,
            FromStepDefinitionId = request.FromStepDefinitionId,
            ActionTypeId = request.ActionTypeId,
            ToStepDefinitionId = request.ToStepDefinitionId,
            ConditionJson = request.ConditionJson
        };

        _context.WorkflowTransitions.Add(transition);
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
