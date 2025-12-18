using MediatR;
using SistemaGestionTramites.Application.DTOs;

namespace SistemaGestionTramites.Application.Queries.Reports;

public record GetBacklogByAreaQuery() : IRequest<List<BacklogByAreaReportDto>>;

