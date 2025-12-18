using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Workflows;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Workflows;

public class AddWorkflowStepCommandHandler : IRequestHandler<AddWorkflowStepCommand, WorkflowStepDefinitionDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<AddWorkflowStepCommandHandler> _logger;

    public AddWorkflowStepCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<AddWorkflowStepCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<WorkflowStepDefinitionDto> Handle(AddWorkflowStepCommand request, CancellationToken cancellationToken)
    {
        // Validar que el workflow existe
        var workflow = await _context.WorkflowDefinitions
            .FirstOrDefaultAsync(w => w.WorkflowDefinitionId == request.WorkflowDefinitionId, cancellationToken);

        if (workflow == null)
            throw new InvalidOperationException($"Workflow {request.WorkflowDefinitionId} no encontrado");

        // Validar que el área existe
        var areaExists = await _context.Areas
            .AnyAsync(a => a.AreaId == request.AreaId && a.IsActive, cancellationToken);

        if (!areaExists)
            throw new InvalidOperationException($"Área {request.AreaId} no encontrada o inactiva");

        // Validar que el StepCode no esté duplicado en el workflow
        var codeExists = await _context.WorkflowStepDefinitions
            .AnyAsync(s => s.WorkflowDefinitionId == request.WorkflowDefinitionId && s.StepCode == request.StepCode, cancellationToken);

        if (codeExists)
            throw new InvalidOperationException($"Ya existe un step con el código {request.StepCode} en este workflow");

        // Si es inicial, validar que no haya otro step inicial
        if (request.IsInitial)
        {
            var hasInitial = await _context.WorkflowStepDefinitions
                .AnyAsync(s => s.WorkflowDefinitionId == request.WorkflowDefinitionId && s.IsInitial, cancellationToken);

            if (hasInitial)
                throw new InvalidOperationException("Ya existe un step inicial en este workflow");
        }

        var step = new WorkflowStepDefinition
        {
            StepDefinitionId = Guid.NewGuid(),
            WorkflowDefinitionId = request.WorkflowDefinitionId,
            StepCode = request.StepCode,
            StepName = request.StepName,
            AreaId = request.AreaId,
            SortOrder = request.SortOrder,
            IsInitial = request.IsInitial,
            IsFinal = request.IsFinal,
            SlaHours = request.SlaHours
        };

        _context.WorkflowStepDefinitions.Add(step);
        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(step)
            .Reference(s => s.Area)
            .LoadAsync(cancellationToken);

        return _mapper.Map<WorkflowStepDefinitionDto>(step);
    }
}
