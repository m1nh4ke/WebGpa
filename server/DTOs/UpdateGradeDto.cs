namespace WebGpa.Api.DTOs;

public class UpdateGradeDto
{
    public string? Note { get; set; }
    public List<GradeComponentDto> Components { get; set; } = [];
}
