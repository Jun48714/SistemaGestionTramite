using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Areas;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Areas;

public class UpdateAreaCommandHandler : IRequestHandler<UpdateAreaCommand, AreaDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateAreaCommandHandler> _logger;

    public UpdateAreaCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<UpdateAreaCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<AreaDto> Handle(UpdateAreaCommand request, CancellationToken cancellationToken)
    {
        var area = await _context.Areas
            .FirstOrDefaultAsync(a => a.AreaId == request.AreaId, cancellationToken);

        if (area == null)
            throw new InvalidOperationException($"Área {request.AreaId} no encontrada");

        // Validar que el código no esté en uso por otra área
        var codeExists = await _context.Areas
            .AnyAsync(a => a.Code == request.Code && a.AreaId != request.AreaId, cancellationToken);

        if (codeExists)
            throw new InvalidOperationException($"Ya existe otro área con el código {request.Code}");

        // Validar ParentAreaId si se proporciona (no puede ser el mismo área)
        if (request.ParentAreaId.HasValue)
        {
            if (request.ParentAreaId.Value == request.AreaId)
                throw new InvalidOperationException("Un área no puede ser su propia área padre");

            var parentExists = await _context.Areas
                .AnyAsync(a => a.AreaId == request.ParentAreaId.Value, cancellationToken);

            if (!parentExists)
                throw new InvalidOperationException($"El área padre {request.ParentAreaId} no existe");
        }

        area.Code = request.Code;
        area.Name = request.Name;
        area.Description = request.Description;
        area.ParentAreaId = request.ParentAreaId;
        area.IsActive = request.IsActive;
        area.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(area)
            .Reference(a => a.ParentArea)
            .LoadAsync(cancellationToken);

        return _mapper.Map<AreaDto>(area);
    }
}
