using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.ActionTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.ActionTypes;

public class GetActionTypeByIdQueryHandler : IRequestHandler<GetActionTypeByIdQuery, ActionTypeDto?>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetActionTypeByIdQueryHandler> _logger;

    public GetActionTypeByIdQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetActionTypeByIdQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<ActionTypeDto?> Handle(GetActionTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var actionType = await _context.ActionTypes
            .FirstOrDefaultAsync(at => at.ActionTypeId == request.ActionTypeId, cancellationToken);

        if (actionType == null)
            return null;

        return _mapper.Map<ActionTypeDto>(actionType);
    }
}
