using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.ActionTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.ActionTypes;

public class UpdateActionTypeCommandHandler : IRequestHandler<UpdateActionTypeCommand, ActionTypeDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateActionTypeCommandHandler> _logger;

    public UpdateActionTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<UpdateActionTypeCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ActionTypeDto> Handle(UpdateActionTypeCommand request, CancellationToken cancellationToken)
    {
        var actionType = await _context.ActionTypes
            .FirstOrDefaultAsync(at => at.ActionTypeId == request.ActionTypeId, cancellationToken);

        if (actionType == null)
            throw new InvalidOperationException($"Tipo de acción {request.ActionTypeId} no encontrado");

        var codeExists = await _context.ActionTypes
            .AnyAsync(at => at.Code == request.Code && at.ActionTypeId != request.ActionTypeId, cancellationToken);

        if (codeExists)
            throw new InvalidOperationException($"Ya existe otro tipo de acción con el código {request.Code}");

        actionType.Code = request.Code;
        actionType.Name = request.Name;
        actionType.IsActive = request.IsActive;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<ActionTypeDto>(actionType);
    }
}
