using System.ComponentModel.DataAnnotations;

namespace RetailWebAPI.DTOs;

public class ProductUpdateDto
{
    [Required]
    [StringLength(100, MinimumLength = 3)]
    public string ProductName { get; set; } = string.Empty;

    [Required]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 10000000)]
    public decimal? Price { get; set; }

    [Required]
    [Range(0, 1000000)]
    public int? StockQuantity { get; set; }

    [Required]
    public bool? IsActive { get; set; }
}