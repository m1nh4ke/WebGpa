namespace WebGpa.Api.DTOs;

public class SemesterGpaDto
{
    public Guid SemesterId { get; set; }
    public string SemesterName { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Term { get; set; }
    public decimal Gpa4 { get; set; }
    public decimal Gpa10 { get; set; }
    public int TotalCredits { get; set; }
    public int PassedCredits { get; set; }
}
