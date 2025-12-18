using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries;

public record GetTramiteByTicketPrivateQuery(string TicketCode, Guid UserId) : IRequest<TrackingPrivateResponse?>;

