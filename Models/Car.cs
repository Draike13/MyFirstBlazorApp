// Models/Car.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace MyFirstBlazorApp.Models;

[Table("cars")] // <-- set to your actual table name if needed
public class Car
{
    // PK by convention
    [Key]
    [Column("id")]
    public int Id { get; set; }

    [Required, StringLength(60)]
    [Column("make")]
    public string Make { get; set; } = "";

    [Required, StringLength(60)]
    [Column("model")]
    public string Model { get; set; } = "";

    [Range(1886, 2100)]
    [Column("year")]
    public int Year { get; set; }

    [StringLength(30)]
    [Column("color")]
    public string Color { get; set; } = "";

    // C# property is Vin (PascalCase), mapped to snake_case "vin"
    [StringLength(32)]
    [Column("vin")]
    public string? Vin { get; set; }

    [StringLength(40)]
    [Column("trim")]
    public string? Trim { get; set; }

    [StringLength(1000)]
    [Column("notes")]
    public string? Notes { get; set; }

    [Column("mileage")]
    public string? Mileage { get; set; } = "";

    // keep as nullable int for now; we can make it a real FK later
    [Column("spec_id")]
    public int? SpecId { get; set; }
}
