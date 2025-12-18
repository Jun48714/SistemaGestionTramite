using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries;

public record GetTramiteByTicketPublicQuery(string TicketCode) : IRequest<TrackingPublicResponse?>;

