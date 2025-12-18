using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries;

public record GetMyTramitesQuery(
    Guid UserId,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResponse<TramiteResponse>>;

