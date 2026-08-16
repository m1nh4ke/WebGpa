namespace WebGpa.Api.DTOs;

public class SimulationGradeDto
{
    public Guid GradeId { get; set; }
    public Guid SubjectId { get; set; }
    public int Credits { get; set; }
    public List<SimulationComponentDto> Components { get; set; } = [];
}
