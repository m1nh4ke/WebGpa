namespace WebGpa.Api.DTOs;

public class PredictRequestDto
{
    public List<SimulationGradeDto> ExistingGrades { get; set; } = [];
    public List<PredictGradeDto> FutureGrades { get; set; } = [];
}
