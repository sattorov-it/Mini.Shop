using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace Infrastructure.Repositories;

public class ProductRepository(ApplicationDbContext appDbContext) : IProductRepository
{
    private readonly ApplicationDbContext _context = appDbContext;

    public async Task<bool> AddProductsAsync(Products product)
    {
        _context.Products.Add(product);
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> UpdateProductsAsync(Products product)
    {
        var p = await _context.Products.FirstOrDefaultAsync(x => x.Id == product.Id);
        if (p != null)
        {
            p.Name = product.Name;
            p.Price = product.Price;
            p.CategoryId = product.CategoryId;
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<bool> DeleteProductsAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
        if (product != null)
        {
            _context.Products.Remove(product);
        }
        var res = await _context.SaveChangesAsync();
        return res > 0;
    }

    public async Task<Products> GetProductsAsync(int id)
    {
        var product = await _context.Products.FirstOrDefaultAsync(x => x.Id == id);
        return product ?? new();
    }

    public async Task<(List<Products> Products, int TotalRecords)> GetProductsAsync(ProductFilter filter)
    {
        var products = _context.Products.AsNoTracking().AsQueryable();

        if (filter.CategoryId.HasValue)
        {
            products = products.Where(x => x.CategoryId == filter.CategoryId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            products = products.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));
        }

        if (filter.MinPrice.HasValue)
        {
            products = products.Where(x => x.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            products = products.Where(x => x.Price <= filter.MaxPrice.Value);
        }

        var totalRecords = await products.CountAsync();
        var offset = ((long)filter.Page - 1) * filter.PageSize;
        if (offset > int.MaxValue)
        {
            return (new List<Products>(), totalRecords);
        }

        var pageProducts = await products
            .OrderBy(x => x.Id)
            .Skip((int)offset)
            .Take(filter.PageSize)
            .ToListAsync();

        return (pageProducts, totalRecords);
    }

    public async Task<List<Products>> GetProductsByCategoryAsync(int categoryId)
    {
        return await _context.Products.Where(x => x.CategoryId == categoryId).ToListAsync();
    }

    public async Task<int> GetAmountOfProductsAsync(ProductFilter filter)
    {
        var products = _context.Products.AsNoTracking().AsQueryable();

        if (filter.CategoryId.HasValue)
        {
            products = products.Where(x => x.CategoryId == filter.CategoryId);
        }

        if (!string.IsNullOrWhiteSpace(filter.Name))
        {
            products = products.Where(x => x.Name.ToLower().Contains(filter.Name.ToLower()));
        }

        if (filter.MinPrice.HasValue)
        {
            products = products.Where(x => x.Price >= filter.MinPrice.Value);
        }

        if (filter.MaxPrice.HasValue)
        {
            products = products.Where(x => x.Price <= filter.MaxPrice.Value);
        }

        return await products.CountAsync();
    }

    public async Task<int> GetAmountOfProductsByCategoryAsync(int categoryId)
    {
        return await _context.Products.CountAsync(x => x.CategoryId == categoryId);
    }

    public async Task<decimal> GetMinPriceOfProductByCategoryAsync(int categoryId)
    {
        return await _context.Products.Where(x => x.CategoryId == categoryId).MinAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<decimal> GetMaxPriceOfProductByCategoryAsync(int categoryId)
    {
        return await _context.Products.Where(x => x.CategoryId == categoryId).MaxAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<decimal> GetAveragePriceOfProductByCategoryAsync(int categoryId)
    {
        return await _context.Products.Where(x => x.CategoryId == categoryId).AverageAsync(x => (decimal?)x.Price) ?? 0;
    }

    public async Task<decimal> GetTotalPriceOfProductsAsync()
    {
        return await _context.Products.SumAsync(x => x.Price);
    }
}