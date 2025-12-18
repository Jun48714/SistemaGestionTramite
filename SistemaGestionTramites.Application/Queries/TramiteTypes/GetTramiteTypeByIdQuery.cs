using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.TramiteTypes;

public record GetTramiteTypeByIdQuery(Guid TramiteTypeId) : IRequest<TramiteTypeDto?>;

