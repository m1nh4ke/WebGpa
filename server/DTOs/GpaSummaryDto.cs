namespace WebGpa.Api.DTOs;

public class GpaSummaryDto
{
    public decimal CumulativeGpa4 { get; set; }
    public decimal CumulativeGpa10 { get; set; }
    public int TotalCreditsAttempted { get; set; }
    public int TotalCreditsPassed { get; set; }
    public string AcademicRanking { get; set; } = string.Empty;
    public List<SemesterGpaDto> ByEachSemester { get; set; } = [];
}
