namespace SistemaGestionTramites.Application.DTOs;

public class BacklogByAreaReportDto
{
    public Guid AreaId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public int PendingCount { get; set; }
    public int InProgressCount { get; set; }
    public int TotalCount { get; set; }
}

public class TramitesByStatusReportDto
{
    public byte StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public int Count { get; set; }
}

public class AvgTimeByAreaReportDto
{
    public Guid AreaId { get; set; }
    public string AreaName { get; set; } = string.Empty;
    public double? AvgHours { get; set; }
    public int CompletedCount { get; set; }
}

