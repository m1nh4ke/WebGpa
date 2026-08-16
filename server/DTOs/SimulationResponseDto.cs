namespace WebGpa.Api.DTOs;

public class SimulationResponseDto
{
    public decimal ProjectedGpa4 { get; set; }
    public decimal ProjectedGpa10 { get; set; }
    public decimal CurrentGpa4 { get; set; }
    public decimal GpaDelta { get; set; }
    public int TotalCredits { get; set; }
    public string ProjectedRanking { get; set; } = string.Empty;
}
