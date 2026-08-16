using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebGpa.Api.Models;

public class Grade
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid UserId { get; set; }

    [Required]
    public Guid SemesterId { get; set; }

    [Required]
    public Guid SubjectId { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    public decimal TotalScore { get; set; }

    [MaxLength(5)]
    public string LetterGrade { get; set; } = string.Empty;

    [Column(TypeName = "decimal(3,2)")]
    public decimal GradePoint4 { get; set; }

    [MaxLength(500)]
    public string? Note { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    [ForeignKey(nameof(UserId))]
    public User? User { get; set; }

    [ForeignKey(nameof(SemesterId))]
    public Semester? Semester { get; set; }

    [ForeignKey(nameof(SubjectId))]
    public Subject? Subject { get; set; }

    public ICollection<GradeComponent> GradeComponents { get; set; } = new List<GradeComponent>();
}
