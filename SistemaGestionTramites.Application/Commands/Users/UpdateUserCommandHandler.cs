using MediatR;
using Microsoft.EntityFrameworkCore;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.Application.Commands.Users;

public class UpdateUserCommandHandler : IRequestHandler<UpdateUserCommand, UserDto>
{
    private readonly SistemaGestionTramitesDbContext _context;

    public UpdateUserCommandHandler(SistemaGestionTramitesDbContext context)
    {
        _context = context;
    }

    public async Task<UserDto> Handle(UpdateUserCommand request, CancellationToken cancellationToken)
    {
        var user = await _context.AppUsers
            .FirstOrDefaultAsync(u => u.UserId == request.UserId, cancellationToken);

        if (user == null)
        {
            throw new InvalidOperationException("Usuario no encontrado");
        }

        user.Email = request.Email;
        user.FullName = request.FullName;
        user.DocumentNumber = request.DocumentNumber;
        user.Phone = request.Phone;
        user.IsActive = request.IsActive;
        user.UpdatedAt = DateTime.UtcNow;

        await _context.SaveChangesAsync(cancellationToken);

        // Cargar roles y áreas
        await _context.Entry(user).Collection(u => u.Roles).LoadAsync(cancellationToken);
        var roles = user.Roles.Select(r => new RoleDto
        {
            RoleId = r.RoleId,
            Name = r.Name,
            Description = r.Description
        }).ToList();

        var areas = await _context.UserAreas
            .Where(ua => ua.UserId == user.UserId)
            .Join(_context.Areas, ua => ua.AreaId, a => a.AreaId, (ua, a) => new { ua, a })
            .Select(x => new UserAreaDto
            {
                UserAreaId = x.ua.UserAreaId,
                AreaId = x.ua.AreaId,
                AreaName = x.a.Name,
                IsPrimary = x.ua.IsPrimary,
                IsActive = x.ua.IsActive
            })
            .ToListAsync(cancellationToken);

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
            Roles = roles,
            Areas = areas
        };
    }
}

