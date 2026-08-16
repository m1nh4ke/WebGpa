namespace WebGpa.Api.DTOs;

public class CreateGradeDto
{
    public Guid SemesterId { get; set; }
    public Guid SubjectId { get; set; }
    public string? Note { get; set; }
    public List<GradeComponentDto> Components { get; set; } = [];
}
