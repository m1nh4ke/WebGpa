using System.ComponentModel.DataAnnotations;

namespace WebGpa.Api.Models;

public class Subject
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    [MaxLength(20)]
    public string Code { get; set; } = string.Empty;

    [Required]
    [MaxLength(255)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public int Credits { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public DateTime UpdatedAt {  get; set; } = DateTime.UtcNow;

    public ICollection<Grade> Grades { get; set; } = new List<Grade>();
}
