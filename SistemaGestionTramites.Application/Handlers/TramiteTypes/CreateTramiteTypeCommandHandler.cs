using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class CreateTramiteTypeCommandHandler : IRequestHandler<CreateTramiteTypeCommand, TramiteTypeDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<CreateTramiteTypeCommandHandler> _logger;

    public CreateTramiteTypeCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<CreateTramiteTypeCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TramiteTypeDto> Handle(CreateTramiteTypeCommand request, CancellationToken cancellationToken)
    {
        // Validar que el código no exista
        var codeExists = await _context.TramiteTypes
            .AnyAsync(tt => tt.Code == request.Code, cancellationToken);

        if (codeExists)
            throw new InvalidOperationException($"Ya existe un tipo de trámite con el código {request.Code}");

        // Validar CategoryId
        var categoryExists = await _context.TramiteCategories
            .AnyAsync(c => c.CategoryId == request.CategoryId, cancellationToken);

        if (!categoryExists)
            throw new InvalidOperationException($"La categoría {request.CategoryId} no existe");

        var tramiteType = new TramiteType
        {
            TramiteTypeId = Guid.NewGuid(),
            CategoryId = request.CategoryId,
            InitialAreaId = request.InitialAreaId,
            Code = request.Code,
            Name = request.Name,
            Description = request.Description,
            DefaultPriority = request.DefaultPriority,
            SlaHours = request.SlaHours,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.TramiteTypes.Add(tramiteType);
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
