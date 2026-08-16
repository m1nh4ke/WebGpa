namespace WebGpa.Api.DTOs;

public class SemesterResponseDto
{
    public Guid Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Term { get; set; }
    public DateTime CreatedAt { get; set; }
    public List<GradeResponseDto> Grades { get; set; } = [];
    public decimal SemesterGpa4 { get; set; }
    public decimal SemesterGpa10 { get; set; }
    public int TotalCredits { get; set; }
}
