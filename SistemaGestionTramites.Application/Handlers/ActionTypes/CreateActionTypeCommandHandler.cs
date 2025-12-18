using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.ActionTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.ActionTypes;

public class CreateActionTypeCommandHandler : IRequestHandler<CreateActionTypeCommand, ActionTypeDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateActionTypeCommandHandler> _logger;

    public CreateActionTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<CreateActionTypeCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ActionTypeDto> Handle(CreateActionTypeCommand request, CancellationToken cancellationToken)
    {
        var exists = await _context.ActionTypes
            .AnyAsync(at => at.Code == request.Code, cancellationToken);

        if (exists)
            throw new InvalidOperationException($"Ya existe un tipo de acción con el código {request.Code}");

        var actionType = new ActionType
        {
            ActionTypeId = Guid.NewGuid(),
            Code = request.Code,
            Name = request.Name,
            IsActive = true
        };

        _context.ActionTypes.Add(actionType);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ActionTypeDto>(actionType);
    }
}
