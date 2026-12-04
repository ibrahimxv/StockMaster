using System.ComponentModel.DataAnnotations;

namespace StockMaster.DTOs.Category;

public class CreateCategoryDto
{
    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100, ErrorMessage = "Category name can't be longer than 100 characters.")]
    public string Name { get; set; } = null!;

    [StringLength(500, ErrorMessage = "Category description can't be longer than 500 characters.")]
    public string? Description { get; set; }
}
 
