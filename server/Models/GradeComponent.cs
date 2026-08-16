using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace WebGpa.Api.Models;

public class GradeComponent
{
    [Key]
    public Guid Id { get; set; }

    [Required]
    public Guid GradeId { get; set; }

    [Required]
    [MaxLength(200)]
    public string ComponentName { get; set; } = string.Empty;

    [Column(TypeName = "decimal(4,2)")]
    [Range(0, 1)]
    public decimal Weight { get; set; }

    [Column(TypeName = "decimal(4,2)")]
    [Range(0, 10)]
    public decimal Score { get; set; }

    [ForeignKey(nameof(GradeId))]
    public Grade? Grade { get; set; }
}
