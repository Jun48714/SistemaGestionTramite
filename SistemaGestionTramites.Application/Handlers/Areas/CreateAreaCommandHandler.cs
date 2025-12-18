using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.Areas;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.Areas;

public class CreateAreaCommandHandler : IRequestHandler<CreateAreaCommand, AreaDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateAreaCommandHandler> _logger;

    public CreateAreaCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<CreateAreaCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<AreaDto> Handle(CreateAreaCommand request, CancellationToken cancellationToken)
    {
        // Validar que el código no exista
        var exists = await _context.Areas
            .AnyAsync(a => a.Code == request.Code, cancellationToken);

        if (exists)
            throw new InvalidOperationException($"Ya existe un área con el código {request.Code}");

        // Validar ParentAreaId si se proporciona
        if (request.ParentAreaId.HasValue)
        {
            var parentExists = await _context.Areas
                .AnyAsync(a => a.AreaId == request.ParentAreaId.Value, cancellationToken);

            if (!parentExists)
                throw new InvalidOperationException($"El área padre {request.ParentAreaId} no existe");
        }

        var area = new Area
        {
            AreaId = Guid.NewGuid(),
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            ParentAreaId = request.ParentAreaId,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.Areas.Add(area);
        await _context.SaveChangesAsync(cancellationToken);

        // Cargar relaciones para el mapeo
        await _context.Entry(area)
            .Reference(a => a.ParentArea)
            .LoadAsync(cancellationToken);

        return _mapper.Map<AreaDto>(area);
    }
}
