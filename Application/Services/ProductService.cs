using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class ProductService(IProductRepository productRepository, IMemoryCache memoryCache) : IProductService
{
    private IProductRepository repository = productRepository;
    private IMemoryCache cache = memoryCache;

    private MemoryCacheEntryOptions options = new()
    {
        SlidingExpiration = TimeSpan.FromMinutes(2),
        AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
        Priority = CacheItemPriority.High
    };

    public async Task<ApiResponse<bool>> AddProductsAsync(CreateProductDto dto)
    {
        var product = new Products() { Name = dto.Name, Price = dto.Price, CategoryId = dto.CategoryId };
        var res = await repository.AddProductsAsync(product);
        cache.Remove("products:total-price");
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateProductsAsync(UpdateProductDto dto)
    {
        var product = new Products() { Id = dto.Id, Name = dto.Name, Price = dto.Price, CategoryId = dto.CategoryId };
        var res = await repository.UpdateProductsAsync(product);
        cache.Remove($"product:{dto.Id}");
        cache.Remove("products:total-price");
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }

    public async Task<ApiResponse<bool>> DeleteProductsAsync(int id)
    {
        var res = await repository.DeleteProductsAsync(id);
        cache.Remove($"product:{id}");
        cache.Remove("products:total-price");
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<GetProductDto>> GetProductsAsync(int id)
    {
        var key = $"product:{id}";

        if (!cache.TryGetValue(key, out GetProductDto? dto))
        {
            var res = await repository.GetProductsAsync(id);
            if (res.Id == 0)
                return new ApiResponse<GetProductDto>(HttpStatusCode.NotFound, "No product with given id.");

            dto = new GetProductDto() { Id = res.Id, Name = res.Name, Price = res.Price, CategoryId = res.CategoryId };
            cache.Set(key, dto, options);
        }

        return new ApiResponse<GetProductDto>(HttpStatusCode.OK, "Product with given id.", dto!);
    }

    public async Task<PagedResponse<List<GetProductDto>>> GetProductsAsync(ProductFilter? filter)
    {
        filter ??= new ProductFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (products, totalRecords) = await repository.GetProductsAsync(filter);
        var res = products.Select(v => new GetProductDto()
        {
            Id = v.Id,
            Name = v.Name,
            Price = v.Price,
            CategoryId = v.CategoryId
        }).ToList();

        return new PagedResponse<List<GetProductDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }

    public async Task<ApiResponse<List<GetProductDto>>> GetProductsByCategoryAsync(int categoryId)
    {
        var products = await repository.GetProductsByCategoryAsync(categoryId);
        var res = products.Select(v => new GetProductDto()
        {
            Id = v.Id,
            Name = v.Name,
            Price = v.Price,
            CategoryId = v.CategoryId
        }).ToList();
        return new ApiResponse<List<GetProductDto>>(HttpStatusCode.OK, "List of products by category.", res);
    }

    public async Task<ApiResponse<int>> GetAmountOfProductsAsync(ProductFilter filter)
    {
        var res = await repository.GetAmountOfProductsAsync(filter);
        return new ApiResponse<int>(HttpStatusCode.OK, "Amount of products.", res);
    }

    public async Task<ApiResponse<int>> GetAmountOfProductsByCategoryAsync(int categoryId)
    {
        var res = await repository.GetAmountOfProductsByCategoryAsync(categoryId);
        return new ApiResponse<int>(HttpStatusCode.OK, "Amount of products by category.", res);
    }

    public async Task<ApiResponse<decimal>> GetMinPriceOfProductByCategoryAsync(int categoryId)
    {
        var res = await repository.GetMinPriceOfProductByCategoryAsync(categoryId);
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Min price of product by category.", res);
    }

    public async Task<ApiResponse<decimal>> GetMaxPriceOfProductByCategoryAsync(int categoryId)
    {
        var res = await repository.GetMaxPriceOfProductByCategoryAsync(categoryId);
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Max price of product by category.", res);
    }

    public async Task<ApiResponse<decimal>> GetAveragePriceOfProductByCategoryAsync(int categoryId)
    {
        var res = await repository.GetAveragePriceOfProductByCategoryAsync(categoryId);
        return new ApiResponse<decimal>(HttpStatusCode.OK, "Average price of product by category.", res);
    }

    public async Task<ApiResponse<decimal>> GetTotalPriceOfProductsAsync()
    {
        if (!cache.TryGetValue("products:total-price", out decimal total))
        {
            total = await repository.GetTotalPriceOfProductsAsync();
            cache.Set("products:total-price", total, options);
        }

        return new ApiResponse<decimal>(HttpStatusCode.OK, "Total price of products.", total);
    }
}