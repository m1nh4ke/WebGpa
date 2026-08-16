namespace WebGpa.Api.Services;

public interface IGradeConversionService
{
    public string ToLetterGrade(decimal score10);
    public decimal ToGradePoint4(decimal score10);
    public string Point4ToLetterGrade(decimal score4);
    public decimal LetterGradeToPoint4(string letterGrade);
}
