using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ProductData.Entities;

[Table("products")]
public class ProductEntity
{
    public int Id { get; set; }

    [Required]
    [MaxLength(100)] // Matches Product model StringLength
    public string Name { get; set; } = string.Empty;

    [Required]
    [Column(TypeName = "decimal(18, 2)")] // Define precision for price
    public decimal Price { get; set; }

    [Required]
    public int Priority { get; set; } // Storing enum as int

    [Required]
    [MaxLength(100)] // Matches Product model StringLength
    public string Producer { get; set; } = string.Empty;

    [Required]
    [Column("production_date")]
    public DateTime ProductionDate { get; set; }

    [MaxLength(500)] // Matches Product model StringLength
    public string? Description { get; set; }
    
    [Column("created_date")]
    public DateTime Created { get; set; }
}