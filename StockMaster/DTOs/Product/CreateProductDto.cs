using System.ComponentModel.DataAnnotations;

namespace StockMaster.DTOs.Product;

public class CreateProductDto
{
    [Required(ErrorMessage = "Product name can't be empty.")]
    [StringLength(100, ErrorMessage = "Product name can't be longer than 100 characters.")]
    public string Name { get; set; } = null!;

    [StringLength(500, ErrorMessage = "Product description can't be longer than 500 characters.")]
    public string? Description { get; set; }

    [Required(ErrorMessage = "Product price can't be empty.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Product price must be a positive number.")]
    public decimal Price { get; set; }

    [Required(ErrorMessage = "Product stock can't be empty.")]
    [Range(0, int.MaxValue, ErrorMessage = "Product stock must be a positive number.")]
    public int Stock { get; set; }

    [Required(ErrorMessage = "Product brand can't be empty.")]
    [StringLength(100, ErrorMessage = "Product brand can't be longer than 100 characters.")]
    public string Brand { get; set; } = null!;
}
