using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries;

public record GetTramiteTimelineQuery(Guid TramiteId) : IRequest<TrackingPrivateResponse?>;

