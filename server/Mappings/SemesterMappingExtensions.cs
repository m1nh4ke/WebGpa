namespace WebGpa.Api.Mappings;

using WebGpa.Api.DTOs;
using WebGpa.Api.Models;

public static class SemesterMappingExtensions
{
    public static SemesterResponseDto ToDto(this Semester semester)
    {
        var grades = semester.Grades?.Select(g => g.ToDto()).ToList() ?? [];
        var totalCredits = grades.Sum(g => g.Credits);
        var semesterGpa4 = totalCredits > 0
            ? Math.Round(grades.Sum(g => g.GradePoint4 * g.Credits) / totalCredits, 2)
            : 0m;
        var semesterGpa10 = totalCredits > 0
            ? Math.Round(grades.Sum(g => g.TotalScore * g.Credits) / totalCredits, 2)
            : 0m;

        return new SemesterResponseDto
        {
            Id = semester.Id,
            Name = semester.Name,
            Year = semester.Year,
            Term = semester.Term,
            CreatedAt = semester.CreatedAt,
            Grades = grades,
            SemesterGpa4 = semesterGpa4,
            SemesterGpa10 = semesterGpa10,
            TotalCredits = totalCredits
        };
    }

    public static Semester ToEntity(this CreateSemesterDto dto, Guid userId)
    {
        return new Semester
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            Name = dto.Name,
            Year = dto.Year,
            Term = dto.Term,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
