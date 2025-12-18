using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Users;

public class GetUsersQuery : IRequest<List<UserDto>>
{
    public bool? IsActive { get; set; }

    public GetUsersQuery(bool? isActive = null)
    {
        IsActive = isActive;
    }
}

