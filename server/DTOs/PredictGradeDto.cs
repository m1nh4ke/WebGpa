namespace WebGpa.Api.DTOs;

public class PredictGradeDto
{
    public string SubjectName { get; set; } = string.Empty;
    public int Credits { get; set; }
    public List<SimulationComponentDto> Components { get; set; } = [];
}
