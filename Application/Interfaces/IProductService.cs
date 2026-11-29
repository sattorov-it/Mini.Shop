using Application.DTOs;
using Application.Responses;
using Domain.Filters;

namespace Application.Interfaces;

public interface IProductService
{
    Task<ApiResponse<bool>> AddProductsAsync(CreateProductDto dto);
    Task<ApiResponse<bool>> UpdateProductsAsync(UpdateProductDto dto);
    Task<ApiResponse<bool>> DeleteProductsAsync(int id);
    Task<ApiResponse<GetProductDto>> GetProductsAsync(int id);
    Task<PagedResponse<List<GetProductDto>>> GetProductsAsync(ProductFilter? filter);
    Task<ApiResponse<List<GetProductDto>>> GetProductsByCategoryAsync(int categoryId);
    Task<ApiResponse<int>> GetAmountOfProductsAsync(ProductFilter filter);
    Task<ApiResponse<int>> GetAmountOfProductsByCategoryAsync(int categoryId);
    Task<ApiResponse<decimal>> GetMinPriceOfProductByCategoryAsync(int categoryId);
    Task<ApiResponse<decimal>> GetMaxPriceOfProductByCategoryAsync(int categoryId);
    Task<ApiResponse<decimal>> GetAveragePriceOfProductByCategoryAsync(int categoryId);
    Task<ApiResponse<decimal>> GetTotalPriceOfProductsAsync();
}