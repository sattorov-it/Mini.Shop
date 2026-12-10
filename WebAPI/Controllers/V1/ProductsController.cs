using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Asp.Versioning;
using Domain.Filters;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Cors;
using Microsoft.AspNetCore.Mvc;

namespace WebAPI.Controllers.V1;
[Authorize]
[ApiController]
[ApiVersion("1.0")]
[Route("api/v{version:apiVersion}/[controller]")]
public class ProductsController(IProductService productService) : ControllerBase
{
    private IProductService service = productService;

    [EnableCors("PublicRead")]
    [HttpGet]
    public async Task<PagedResponse<List<GetProductDto>>> GetProducts([FromQuery] ProductFilter filter)
    {
        return await service.GetProductsAsync(filter);
    }

    [HttpGet("{id:int}")]
    public async Task<ApiResponse<GetProductDto>> GetProduct(int id)
    {
        return await service.GetProductsAsync(id);
    }

    [HttpGet("by-category/{categoryId:int}")]
    public async Task<PagedResponse<List<GetProductDto>>> GetProductsByCategory(int categoryId, [FromQuery] ProductFilter filter)
    {
        filter.CategoryId = categoryId;
        return await service.GetProductsAsync(filter);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPost]
    public async Task<ApiResponse<bool>> AddProduct(CreateProductDto dto)
    {
        return await service.AddProductsAsync(dto);
    }

    [Authorize(Roles = "Admin,Manager")]
    [HttpPut]
    public async Task<ApiResponse<bool>> UpdateProduct(UpdateProductDto dto)
    {
        return await service.UpdateProductsAsync(dto);
    }

    [DisableCors]
    [Authorize(Roles = "Admin")]
    [HttpDelete]
    public async Task<ApiResponse<bool>> DeleteProduct(int id)
    {
        return await service.DeleteProductsAsync(id);
    }

    [HttpGet("amount")]
    public async Task<ApiResponse<int>> GetAmountOfProducts([FromQuery] ProductFilter filter)
    {
        return await service.GetAmountOfProductsAsync(filter);
    }

    [HttpGet("amount/by-category/{categoryId:int}")]
    public async Task<ApiResponse<int>> GetAmountOfProductsByCategory(int categoryId)
    {
        return await service.GetAmountOfProductsByCategoryAsync(categoryId);
    }

    [HttpGet("min-price/by-category/{categoryId:int}")]
    public async Task<ApiResponse<decimal>> GetMinPriceByCategory(int categoryId)
    {
        return await service.GetMinPriceOfProductByCategoryAsync(categoryId);
    }

    [HttpGet("max-price/by-category/{categoryId:int}")]
    public async Task<ApiResponse<decimal>> GetMaxPriceByCategory(int categoryId)
    {
        return await service.GetMaxPriceOfProductByCategoryAsync(categoryId);
    }

    [HttpGet("average-price/by-category/{categoryId:int}")]
    public async Task<ApiResponse<decimal>> GetAveragePriceByCategory(int categoryId)
    {
        return await service.GetAveragePriceOfProductByCategoryAsync(categoryId);
    }

    [Authorize(Policy = "SalesOnly")]
    [HttpGet("total-price")]
    public async Task<ApiResponse<decimal>> GetTotalPrice()
    {
        return await service.GetTotalPriceOfProductsAsync();
    }
}