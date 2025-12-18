using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Reports;

public record GetTramitesByStatusQuery() : IRequest<List<TramitesByStatusReportDto>>;

