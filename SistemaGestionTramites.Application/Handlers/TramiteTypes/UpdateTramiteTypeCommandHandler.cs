using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class UpdateTramiteTypeCommandHandler : IRequestHandler<UpdateTramiteTypeCommand, TramiteTypeDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateTramiteTypeCommandHandler> _logger;

    public UpdateTramiteTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<UpdateTramiteTypeCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TramiteTypeDto> Handle(UpdateTramiteTypeCommand request, CancellationToken cancellationToken)
    {
        var tramiteType = await _context.TramiteTypes
            .FirstOrDefaultAsync(tt => tt.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (tramiteType == null)
            throw new InvalidOperationException($"Tipo de trámite {request.TramiteTypeId} no encontrado");

        // Validar que el código no esté en uso por otro tipo
        var codeExists = await _context.TramiteTypes
            .AnyAsync(tt => tt.Code == request.Code && tt.TramiteTypeId != request.TramiteTypeId, cancellationToken);

        if (codeExists)
            throw new InvalidOperationException($"Ya existe otro tipo de trámite con el código {request.Code}");

        tramiteType.Code = request.Code;
        tramiteType.Name = request.Name;
        tramiteType.Description = request.Description;
        tramiteType.IsActive = request.IsActive;
        tramiteType.DefaultPriority = request.DefaultPriority;
        tramiteType.SlaHours = request.SlaHours;
        tramiteType.InitialAreaId = request.InitialAreaId;
        tramiteType.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(tramiteType)
            .Reference(t => t.Category)
            .LoadAsync(cancellationToken);
        
        if (tramiteType.InitialAreaId.HasValue)
        {
            await _context.Entry(tramiteType)
                .Reference(t => t.InitialArea)
                .LoadAsync(cancellationToken);
        }

        return _mapper.Map<TramiteTypeDto>(tramiteType);
    }
}
