using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Commands.Users;

public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, UserDto>
{
    private readonly SistemaGestionTramitesDbContext _context;

    public CreateUserCommandHandler(SistemaGestionTramitesDbContext context)
    {
        _context = context;
    }

    public async Task<UserDto> Handle(CreateUserCommand request, CancellationToken cancellationToken)
    {
        // Verificar que el username no exista
        var exists = await _context.AppUsers
            .AnyAsync(u => u.Username == request.Username, cancellationToken);

        if (exists)
        {
            throw new InvalidOperationException($"El usuario '{request.Username}' ya existe");
        }

        var user = new AppUser
        {
            UserId = Guid.NewGuid(),
            Username = request.Username,
            PasswordHash = request.Password, // En producción usar BCrypt
            Email = request.Email,
            FullName = request.FullName,
            DocumentNumber = request.DocumentNumber,
            Phone = request.Phone,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        _context.AppUsers.Add(user);
        await _context.SaveChangesAsync(cancellationToken);

        return new UserDto
        {
            UserId = user.UserId,
            Username = user.Username,
            Email = user.Email,
            FullName = user.FullName,
            DocumentNumber = user.DocumentNumber,
            Phone = user.Phone,
            IsActive = user.IsActive,
            CreatedAt = user.CreatedAt,
            Roles = new List<RoleDto>(),
            Areas = new List<UserAreaDto>()
        };
    }
}

