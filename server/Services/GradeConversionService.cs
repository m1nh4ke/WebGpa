namespace WebGpa.Api.Services;

public class GradeConversionService : IGradeConversionService
{
    private static readonly (decimal MinValue, string Letter, decimal Point4)[] _table =
        [
            (8.95m, "A+", 4.0m),
            (8.45m, "A",  3.7m),
            (7.95m, "B+", 3.5m),
            (6.95m, "B",  3.0m),
            (6.45m, "C+", 2.5m),
            (5.45m, "C",  2.0m),
            (4.95m, "D+", 1.5m),
            (3.95m, "D",  1.0m),
            (0.0m, "F",  0.0m),
        ];

    public string ToLetterGrade(decimal score10)
    {
        score10 = Math.Clamp(score10, 0m, 10m);
        return _table.First(r => score10 >= r.MinValue).Letter;
    }

    public decimal ToGradePoint4(decimal score10)
    {
        score10 = Math.Clamp(score10, 0m, 10m);
        return _table.First(r => score10 >= r.MinValue).Point4;
    }

    public string Point4ToLetterGrade(decimal score4)
    {
        var row = _table.LastOrDefault(r => r.Point4 <= score4);
        return row.Letter == default ? "A+" : row.Letter;
    }

    public decimal LetterGradeToPoint4(string letterGrade)
    {
        var row = _table.FirstOrDefault(r => r.Letter.Equals(letterGrade, StringComparison.OrdinalIgnoreCase));
        return row == default ? 0m : row.Point4;
    }
}
