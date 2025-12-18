using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Reports;

public record GetAvgTimeByAreaQuery() : IRequest<List<AvgTimeByAreaReportDto>>;

