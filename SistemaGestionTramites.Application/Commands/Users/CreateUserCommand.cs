using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Commands.Users;

public class CreateUserCommand : IRequest<UserDto>
{
    public string Username { get; set; }
    public string Password { get; set; }
    public string? Email { get; set; }
    public string FullName { get; set; }
    public string? DocumentNumber { get; set; }
    public string? Phone { get; set; }

    public CreateUserCommand(
        string username,
        string password,
        string? email,
        string fullName,
        string? documentNumber,
        string? phone)
    {
        Username = username;
        Password = password;
        Email = email;
        FullName = fullName;
        DocumentNumber = documentNumber;
        Phone = phone;
    }
}

