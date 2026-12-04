namespace StockMaster.Storage;

using StockMaster.Models;
using StockMaster.Enums;
using System.Net;

public class InMemoryDatabase
{
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Sale> Sales { get; set; } = new List<Sale>();
    public List<Category> Categories { get; set; } = new List<Category>();

    private int _productIdCounter = 1;
    private int _saleIdCounter = 1;
    private int _categoryIdCounter = 1;

    public InMemoryDatabase()
    {
        SeedData();
    }

    public int GetNextProductId()
    {
        return _productIdCounter++;
    }

    public int GetNextSaleId()
    {
        return _saleIdCounter++;
    }

    public int GetNextCategoryId()
    {
        return _categoryIdCounter++;
    }

    private void SeedData()
    {
        Categories.AddRange(new List<Category>
        {
            new Category { Id = GetNextCategoryId(), Name = "Electronics", Description = "Electronic devices and accessories", CreatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = GetNextCategoryId(), Name = "Clothing", Description = "Apparel and fashion items", CreatedAt = DateTime.UtcNow, IsActive = true },
            new Category { Id = GetNextCategoryId(), Name = "Books", Description = "Printed and digital books", CreatedAt = DateTime.UtcNow, IsActive = true }
        });

        Products.AddRange(new List<Product>
        {
            new Product { Id = GetNextProductId(), Name = "Smartphone", Description = "Latest model smartphone", Price = 699.99m, CreatedAt = DateTime.UtcNow, IsActive = true },
            new Product { Id = GetNextProductId(), Name = "Laptop", Description = "High-performance laptop", Price = 1299.99m, CreatedAt = DateTime.UtcNow, IsActive = true },
            new Product { Id = GetNextProductId(), Name = "T-Shirt", Description = "Cotton t-shirt", Price = 19.99m, CreatedAt = DateTime.UtcNow, IsActive = true },
            new Product { Id = GetNextProductId(), Name = "Novel", Description = "Bestselling novel", Price = 14.99m, CreatedAt = DateTime.UtcNow, IsActive = true },
            new Product { Id = GetNextProductId(), Name = "Headphones", Description = "Noise-cancelling headphones", Price = 199.99m, CreatedAt = DateTime.UtcNow, IsActive = true }
        });

        Sales.AddRange(new List<Sale>
        {
            new Sale { Id = GetNextSaleId(), Quantity = 2, TotalPrice = 1399.98m, SaleDate = DateTime.UtcNow },
            new Sale { Id = GetNextSaleId(), Quantity = 5, TotalPrice = 99.95m, SaleDate = DateTime.UtcNow },
            new Sale { Id = GetNextSaleId(), Quantity = 3, TotalPrice = 44.97m, SaleDate = DateTime.UtcNow }
        });
    }
}
