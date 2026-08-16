namespace WebGpa.Api.DTOs;

public class SimulationComponentDto
{
    public string ComponentName { get; set; } = string.Empty;
    public decimal Weight { get; set; }
    public decimal Score { get; set; }
}
