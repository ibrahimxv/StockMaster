using StockMaster.Enums;
using System.ComponentModel.DataAnnotations;

namespace StockMaster.DTOs.Sale;

public class CreateSaleDto
{
    [Required(ErrorMessage = "Product name is required.")]
    public string ProductName { get; set; } = null!;

    [Required(ErrorMessage = "Quantity is required.")]
    [Range(1, int.MaxValue, ErrorMessage = "Quantity must be a positive number.")]
    public int Quantity { get; set; }

    [Required(ErrorMessage = "Unit price is required.")]
    [Range(0.01, double.MaxValue, ErrorMessage = "Unit price must be a positive number.")]
    public decimal UnitPrice { get; set; }

    [Required(ErrorMessage = "Customer name is required.")]
    public string CustomerName { get; set; } = null!;

    public SaleStatus Status { get; set; } = SaleStatus.Completed;
}
