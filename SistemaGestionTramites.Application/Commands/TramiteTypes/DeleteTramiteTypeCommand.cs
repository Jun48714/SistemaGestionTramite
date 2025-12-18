using MediatR;

namespace SistemaGestionTramites.Application.Commands.TramiteTypes;

public record DeleteTramiteTypeCommand(Guid TramiteTypeId) : IRequest<Unit>;

