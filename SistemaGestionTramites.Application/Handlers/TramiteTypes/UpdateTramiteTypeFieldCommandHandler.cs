using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class UpdateTramiteTypeFieldCommandHandler : IRequestHandler<UpdateTramiteTypeFieldCommand, TramiteTypeFieldDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<UpdateTramiteTypeFieldCommandHandler> _logger;

    public UpdateTramiteTypeFieldCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<UpdateTramiteTypeFieldCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TramiteTypeFieldDto> Handle(UpdateTramiteTypeFieldCommand request, CancellationToken cancellationToken)
    {
        var field = await _context.TramiteTypeFields
            .FirstOrDefaultAsync(f => f.TramiteTypeFieldId == request.FieldId && 
                                     f.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (field == null)
            throw new InvalidOperationException($"Campo {request.FieldId} no encontrado en el tipo de trámite {request.TramiteTypeId}");

        // Validar que el FieldKey no esté duplicado
        var keyExists = await _context.TramiteTypeFields
            .AnyAsync(f => f.TramiteTypeId == request.TramiteTypeId && 
                          f.FieldKey == request.FieldKey && 
                          f.TramiteTypeFieldId != request.FieldId, cancellationToken);

        if (keyExists)
            throw new InvalidOperationException($"Ya existe otro campo con la clave {request.FieldKey} en este tipo de trámite");

        field.FieldKey = request.FieldKey;
        field.Label = request.Label;
        field.DataType = request.DataType;
        field.IsRequired = request.IsRequired;
        field.SortOrder = request.SortOrder;
        field.OptionsJson = request.OptionsJson;

        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TramiteTypeFieldDto>(field);
    }
}

