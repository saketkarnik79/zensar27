using System.ComponentModel.DataAnnotations;

namespace RetailWebAPI.DTOs;

public class ProductCreateDto
{
    [Required(ErrorMessage = "Product name is required.")]
    [StringLength(100, MinimumLength = 3)]
    public string ProductName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Category is required.")]
    [StringLength(50)]
    public string Category { get; set; } = string.Empty;

    [Required]
    [Range(0.01, 10000000,
        ErrorMessage = "Price must be greater than zero.")]
    public decimal? Price { get; set; }

    [Required]
    [Range(0, 1000000,
        ErrorMessage = "Stock quantity cannot be negative.")]
    public int? StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;
}