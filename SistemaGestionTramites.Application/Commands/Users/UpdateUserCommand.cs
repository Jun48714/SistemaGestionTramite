using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Users;

public class UpdateUserCommand : IRequest<UserDto>
{
    public Guid UserId { get; set; }
    public string? Email { get; set; }
    public string FullName { get; set; }
    public string? DocumentNumber { get; set; }
    public string? Phone { get; set; }
    public bool IsActive { get; set; }

    public UpdateUserCommand(
        Guid userId,
        string? email,
        string fullName,
        string? documentNumber,
        string? phone,
        bool isActive)
    {
        UserId = userId;
        Email = email;
        FullName = fullName;
        DocumentNumber = documentNumber;
        Phone = phone;
        IsActive = isActive;
    }
}

