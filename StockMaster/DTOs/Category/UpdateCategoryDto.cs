using System.ComponentModel.DataAnnotations;

namespace StockMaster.DTOs.Category;

public class UpdateCategoryDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Category name is required.")]
    [StringLength(100)]
    public string Name { get; set; } = null!;

    [StringLength(500, ErrorMessage = "Category description can't be longer than 500 characters.")]
    public string? Description { get; set; }
    public bool IsActive { get; set; }
}
