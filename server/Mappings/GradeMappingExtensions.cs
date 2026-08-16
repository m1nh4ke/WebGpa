namespace WebGpa.Api.Mappings;

using WebGpa.Api.DTOs;
using WebGpa.Api.Models;

public static class GradeMappingExtensions
{
    public static GradeResponseDto ToDto(this Grade grade)
    {
        return new GradeResponseDto
        {
            Id = grade.Id,
            SemesterId = grade.SemesterId,
            SubjectCode = grade.Subject?.Code ?? string.Empty,
            SubjectName = grade.Subject?.Name ?? string.Empty,
            Credits = grade.Subject?.Credits ?? 0,
            TotalScore = grade.TotalScore,
            LetterGrade = grade.LetterGrade,
            GradePoint4 = grade.GradePoint4,
            Note = grade.Note,
            CreatedAt = grade.CreatedAt,
            UpdatedAt = grade.UpdatedAt,
            Components = grade.GradeComponents.Select(c => c.ToDto()).ToList()
        };
    }

    public static GradeComponentDto ToDto(this GradeComponent component)
    {
        return new GradeComponentDto
        {
            ComponentName = component.ComponentName,
            Weight = component.Weight,
            Score = component.Score
        };
    }

    public static Grade ToEntity(this CreateGradeDto dto, Guid userId)
    {
        return new Grade
        {
            Id = Guid.NewGuid(),
            UserId = userId,
            SemesterId = dto.SemesterId,
            SubjectId = dto.SubjectId,
            Note = dto.Note,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            GradeComponents = dto.Components.Select(c => c.ToEntity()).ToList()
        };
    }

    public static GradeComponent ToEntity(this GradeComponentDto dto)
    {
        return new GradeComponent
        {
            Id = Guid.NewGuid(),
            ComponentName = dto.ComponentName,
            Weight = dto.Weight,
            Score = dto.Score
        };
    }
}
