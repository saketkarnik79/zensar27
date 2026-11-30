using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EFCoreDemo.Models;

public class Product
{
    [Key]
    [Column(TypeName = "int")]
    public int ProductId { get; set; }

    [Required]
    [Column(TypeName ="nvarchar(100)")]
    [StringLength(100)]
    public string ProductName { get; set; } = string.Empty;

    // [Required]
    // [StringLength(50)]
    // public string Category { get; set; } = string.Empty;

    [Column(TypeName = "decimal(18,2)")]
    [Range(0, 10000000)]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue)]
    public int Quantity { get; set; }

    // Foreign Key
    public int CategoryId { get; set; }

    // Navigation Property
    public Category Category { get; set; } = null!;
}