namespace WebGpa.Api.DTOs;

public class UpdateSemesterDto
{
    public string Name { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Term { get; set; }
}
