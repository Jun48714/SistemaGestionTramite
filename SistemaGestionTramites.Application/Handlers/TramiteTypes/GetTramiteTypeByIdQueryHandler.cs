using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.TramiteTypes;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class GetTramiteTypeByIdQueryHandler : IRequestHandler<GetTramiteTypeByIdQuery, TramiteTypeDto?>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<GetTramiteTypeByIdQueryHandler> _logger;

    public GetTramiteTypeByIdQueryHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<GetTramiteTypeByIdQueryHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TramiteTypeDto?> Handle(GetTramiteTypeByIdQuery request, CancellationToken cancellationToken)
    {
        var tramiteType = await _context.TramiteTypes
            .Include(t => t.Category)
            .Include(t => t.InitialArea)
            .Include(t => t.TramiteTypeFields)
            .Include(t => t.TramiteTypeRequiredDocuments)
            .ThenInclude(rd => rd.DocumentType)
            .FirstOrDefaultAsync(t => t.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (tramiteType == null)
            return null;

        return _mapper.Map<TramiteTypeDto>(tramiteType);
    }
}
