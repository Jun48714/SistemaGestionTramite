using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Areas;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Areas;

public class GetAreaByIdQueryHandler : IRequestHandler<GetAreaByIdQuery, AreaDto?>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetAreaByIdQueryHandler> _logger;

    public GetAreaByIdQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetAreaByIdQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<AreaDto?> Handle(GetAreaByIdQuery request, CancellationToken cancellationToken)
    {
        var area = await _context.Areas
            .Include(a => a.ParentArea)
            .FirstOrDefaultAsync(a => a.AreaId == request.AreaId, cancellationToken);

        if (area == null)
            return null;

        return _mapper.Map<AreaDto>(area);
    }
}
