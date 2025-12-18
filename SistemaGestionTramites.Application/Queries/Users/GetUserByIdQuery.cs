using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Users;

public class GetUserByIdQuery : IRequest<UserDto?>
{
    public Guid UserId { get; set; }

    public GetUserByIdQuery(Guid userId)
    {
        UserId = userId;
    }
}

