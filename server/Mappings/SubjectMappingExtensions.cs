namespace WebGpa.Api.Mappings;

using WebGpa.Api.DTOs;
using WebGpa.Api.Models;

public static class SubjectMappingExtensions
{
    public static SubjectResponseDto ToDto(this Subject subject)
    {
        return new SubjectResponseDto
        {
            Id = subject.Id,
            Code = subject.Code,
            Name = subject.Name,
            Credits = subject.Credits
        };
    }

    public static Subject ToEntity(this CreateSubjectDto dto)
    {
        return new Subject
        {
            Id = Guid.NewGuid(),
            Code = dto.Code,
            Name = dto.Name,
            Credits = dto.Credits,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow
        };
    }
}
