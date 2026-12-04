using System.ComponentModel.DataAnnotations;

namespace StockMaster.DTOs.Product;

public class UpdateProductDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Product name can't be empty.")]
    public string Name { get; set; } = null!;
    public string? Description { get; set; }

    [Range(0.01, double.MaxValue, ErrorMessage = "Product price must be a positive number.")]
    public decimal Price { get; set; }

    [Range(0, int.MaxValue, ErrorMessage = "Product stock must be a positive number.")]
    public int Stock { get; set; }
    [Required(ErrorMessage = "Product brand can't be empty.")]
    public string Brand { get; set; } = null!;
    public bool IsActive { get; set; }
}
