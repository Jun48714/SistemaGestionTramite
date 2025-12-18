using AutoMapper;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using SistemaGestionTramites.Application.Commands.TramiteTypes;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Handlers.TramiteTypes;

public class AddTramiteTypeFieldCommandHandler : IRequestHandler<AddTramiteTypeFieldCommand, TramiteTypeFieldDto>
{
    private readonly SistemaGestionTramitesDbContext _context;
    private readonly IMapper _mapper;
    private readonly ILogger<AddTramiteTypeFieldCommandHandler> _logger;

    public AddTramiteTypeFieldCommandHandler(
        SistemaGestionTramitesDbContext context,
        IMapper mapper,
        ILogger<AddTramiteTypeFieldCommandHandler> logger)
    {
        _context = context;
        _mapper = mapper;
        _logger = logger;
    }

    public async Task<TramiteTypeFieldDto> Handle(AddTramiteTypeFieldCommand request, CancellationToken cancellationToken)
    {
        // Validar que el TramiteType existe
        var tramiteTypeExists = await _context.TramiteTypes
            .AnyAsync(tt => tt.TramiteTypeId == request.TramiteTypeId, cancellationToken);

        if (!tramiteTypeExists)
            throw new InvalidOperationException($"Tipo de trámite {request.TramiteTypeId} no encontrado");

        // Validar que el FieldKey no esté duplicado
        var keyExists = await _context.TramiteTypeFields
            .AnyAsync(f => f.TramiteTypeId == request.TramiteTypeId && f.FieldKey == request.FieldKey, cancellationToken);

        if (keyExists)
            throw new InvalidOperationException($"Ya existe un campo con la clave {request.FieldKey} en este tipo de trámite");

        var field = new TramiteTypeField
        {
            TramiteTypeFieldId = Guid.NewGuid(),
            TramiteTypeId = request.TramiteTypeId,
            FieldKey = request.FieldKey,
            Label = request.Label,
            DataType = request.DataType,
            IsRequired = request.IsRequired,
            SortOrder = request.SortOrder,
            OptionsJson = request.OptionsJson
        };

        _context.TramiteTypeFields.Add(field);
        await _context.SaveChangesAsync(cancellationToken);

        return _mapper.Map<TramiteTypeFieldDto>(field);
    }
}

