namespace WebGpa.Api.DTOs;

public class GradeResponseDto
{
    public Guid Id { get; set; }
    public Guid SemesterId { get; set; }
    public string SubjectCode { get; set; } = string.Empty;
    public string SubjectName { get; set; } = string.Empty;
    public int Credits { get; set; }
    public decimal TotalScore { get; set; }
    public string LetterGrade { get; set; } = string.Empty;
    public decimal GradePoint4 { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
    public List<GradeComponentDto> Components { get; set; } = [];
}
