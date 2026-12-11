using System.ComponentModel.DataAnnotations;

namespace RetailWebAPI.DTOs;

public class ProductPatchDto
{
    [StringLength(100, MinimumLength = 3)]
    public string? ProductName { get; set; }

    [StringLength(50, MinimumLength = 1)]
    public string? Category { get; set; }

    [Range(0.01, 10000000)]
    public decimal? Price { get; set; }

    [Range(0, 1000000)]
    public int? StockQuantity { get; set; }

    public bool? IsActive { get; set; }
}