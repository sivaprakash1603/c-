using Microsoft.EntityFrameworkCore;
using Task10.Data;
using Task10.Models;

namespace Task10.Services;

public sealed class ProductService : IProductService
{
    private readonly AppDbContext _dbContext;
    private readonly ILogger<ProductService> _logger;

    public ProductService(AppDbContext dbContext, ILogger<ProductService> logger)
    {
        _dbContext = dbContext;
        _logger = logger;
    }

    public Task<List<Product>> GetAllAsync() => _dbContext.Products.AsNoTracking().ToListAsync();

    public Task<Product?> GetByIdAsync(int id) => _dbContext.Products.AsNoTracking().FirstOrDefaultAsync(product => product.Id == id);

    public async Task<Product> CreateAsync(Product product)
    {
        _dbContext.Products.Add(product);
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Created product {ProductId}", product.Id);
        return product;
    }

    public async Task<bool> UpdateAsync(int id, Product product)
    {
        var existing = await _dbContext.Products.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        existing.Name = product.Name;
        existing.Price = product.Price;
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Updated product {ProductId}", id);
        return true;
    }

    public async Task<bool> DeleteAsync(int id)
    {
        var existing = await _dbContext.Products.FindAsync(id);
        if (existing is null)
        {
            return false;
        }

        _dbContext.Products.Remove(existing);
        await _dbContext.SaveChangesAsync();
        _logger.LogInformation("Deleted product {ProductId}", id);
        return true;
    }
}
