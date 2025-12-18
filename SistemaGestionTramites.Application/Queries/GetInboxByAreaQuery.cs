using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries;

public record GetInboxByAreaQuery(
    Guid AreaId,
    byte? Status = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResponse<InboxItemResponse>>;

