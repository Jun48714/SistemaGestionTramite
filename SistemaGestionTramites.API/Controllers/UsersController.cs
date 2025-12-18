using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SistemaGestionTramites.Application.Commands.Users;
using SistemaGestionTramites.Application.DTOs;
using SistemaGestionTramites.Application.Queries.Users;
using SistemaGestionTramites.Infrastructure.Data;

namespace SistemaGestionTramites.API.Controllers;

[ApiController]
[Route("api/v1/admin/users")]
[Authorize(Policy = "AdminOnly")]
[Produces("application/json")]
public class UsersController : ControllerBase
{
    private readonly IMediator _mediator;
    private readonly SistemaGestionTramitesDbContext _context;

    public UsersController(IMediator mediator, SistemaGestionTramitesDbContext context)
    {
        _mediator = mediator;
        _context = context;
    }

    /// <summary>
    /// Obtener todos los usuarios
    /// </summary>
    [HttpGet]
    [ProducesResponseType(typeof(List<UserDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<UserDto>>> GetAll([FromQuery] bool? isActive = null)
    {
        var query = new GetUsersQuery(isActive);
        var result = await _mediator.Send(query);
        return Ok(result);
    }

    /// <summary>
    /// Obtener usuario por ID
    /// </summary>
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> GetById(Guid id)
    {
        var query = new GetUserByIdQuery(id);
        var result = await _mediator.Send(query);
        
        if (result == null)
            return NotFound();
            
        return Ok(result);
    }

    /// <summary>
    /// Crear nuevo usuario
    /// </summary>
    [HttpPost]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<UserDto>> Create([FromBody] CreateUserRequest request)
    {
        var command = new CreateUserCommand(
            request.Username,
            request.Password,
            request.Email,
            request.FullName,
            request.DocumentNumber,
            request.Phone);
            
        var result = await _mediator.Send(command);
        return CreatedAtAction(nameof(GetById), new { id = result.UserId }, result);
    }

    /// <summary>
    /// Actualizar usuario
    /// </summary>
    [HttpPut("{id}")]
    [ProducesResponseType(typeof(UserDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<UserDto>> Update(Guid id, [FromBody] UpdateUserRequest request)
    {
        var command = new UpdateUserCommand(
            id,
            request.Email,
            request.FullName,
            request.DocumentNumber,
            request.Phone,
            request.IsActive);
            
        var result = await _mediator.Send(command);
        return Ok(result);
    }

    /// <summary>
    /// Eliminar usuario
    /// </summary>
    [HttpDelete("{id}")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> Delete(Guid id)
    {
        var command = new DeleteUserCommand(id);
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Asignar roles a usuario
    /// </summary>
    [HttpPost("{id}/roles")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignRoles(Guid id, [FromBody] AssignRolesRequest request)
    {
        var command = new AssignRolesCommand(id, request.RoleIds);
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Asignar áreas a usuario
    /// </summary>
    [HttpPost("{id}/areas")]
    [ProducesResponseType(StatusCodes.Status204NoContent)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> AssignAreas(Guid id, [FromBody] AssignAreasRequest request)
    {
        var command = new AssignAreasCommand(id, request.AreaIds, request.PrimaryAreaId);
        await _mediator.Send(command);
        return NoContent();
    }

    /// <summary>
    /// Obtener roles disponibles
    /// </summary>
    [HttpGet("roles")]
    [ProducesResponseType(typeof(List<RoleDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<List<RoleDto>>> GetRoles()
    {
        var roles = await _context.Roles
            .Select(r => new RoleDto
            {
                RoleId = r.RoleId,
                Name = r.Name,
                Description = r.Description
            })
            .ToListAsync();
        return Ok(roles);
    }
}

public class AssignRolesRequest
{
    public List<Guid> RoleIds { get; set; } = new();
}

public class AssignAreasRequest
{
    public List<Guid> AreaIds { get; set; } = new();
    public Guid? PrimaryAreaId { get; set; }
}

