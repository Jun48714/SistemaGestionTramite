using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries;

public record GetMyInboxQuery(
    Guid UserId,
    byte? Status = null,
    int Page = 1,
    int PageSize = 10
) : IRequest<PagedResponse<InboxItemResponse>>;

