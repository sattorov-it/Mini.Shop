using System.Net;
using Application.DTOs;
using Application.Interfaces;
using Application.Responses;
using Domain.Filters;
using Domain.Interfaces;
using Domain.Models;
using Microsoft.Extensions.Caching.Memory;

namespace Application.Services;

public class CategoryService(ICategoryRepository categoryRepository, IMemoryCache memoryCache) : ICategoryService
{
    private ICategoryRepository repository = categoryRepository;
    private IMemoryCache cache = memoryCache;

    public async Task<ApiResponse<bool>> AddCategoryAsync(CreateCategoryDto dto)
    {
        var category = new Category() { Name = dto.Name };
        var res = await repository.AddCategoryAsync(category);
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Added!", res)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not added.", res);
    }

    public async Task<ApiResponse<bool>> UpdateCategoryAsync(UpdateCategoryDto dto)
    {
        var category = new Category() { Id = dto.Id, Name = dto.Name };
        var res = await repository.UpdateCategoryAsync(category);
        cache.Remove($"category:{dto.Id}");
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Updated!", res)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not updated.", res);
    }

    public async Task<ApiResponse<bool>> DeleteCategoryAsync(int id)
    {
        var res = await repository.DeleteCategoryAsync(id);
        cache.Remove($"category:{id}");
        return res
            ? new ApiResponse<bool>(HttpStatusCode.OK, "Deleted!", res)
            : new ApiResponse<bool>(HttpStatusCode.InternalServerError, "Not deleted.", res);
    }

    public async Task<ApiResponse<GetCategoryDto>> GetCategoryAsync(int id)
    {
        var key = $"category:{id}";

        if (!cache.TryGetValue(key, out GetCategoryDto? dto))
        {
            var res = await repository.GetCategoryAsync(id);
            if (res.Id == 0)
                return new ApiResponse<GetCategoryDto>(HttpStatusCode.NotFound, "No category with given id.");

            dto = new GetCategoryDto() { Id = res.Id, Name = res.Name };

            cache.Set(key, dto, new MemoryCacheEntryOptions
            {
                SlidingExpiration = TimeSpan.FromMinutes(2),
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(30),
                Priority = CacheItemPriority.High
            });
        }

        return new ApiResponse<GetCategoryDto>(HttpStatusCode.OK, "Category with given id.", dto!);
    }

    public async Task<PagedResponse<List<GetCategoryDto>>> GetCategorysAsync(CategoryFilter? filter)
    {
        filter ??= new CategoryFilter();
        filter.Page = Math.Max(1, filter.Page);
        filter.PageSize = Math.Clamp(filter.PageSize, 1, 100);

        var (categories, totalRecords) = await repository.GetCategorysAsync(filter);
        var res = categories.Select(v => new GetCategoryDto() { Id = v.Id, Name = v.Name }).ToList();

        return new PagedResponse<List<GetCategoryDto>>()
        {
            Data = res,
            Page = filter.Page,
            PageSize = filter.PageSize,
            TotalRecords = totalRecords,
            TotalPages = (int)Math.Ceiling(totalRecords / (double)filter.PageSize)
        };
    }

    public async Task<ApiResponse<int>> GetAmountOfCategorysAsync(CategoryFilter filter)
    {
        var res = await repository.GetAmountOfCategorysAsync(filter);
        return new ApiResponse<int>(HttpStatusCode.OK, "Amount of categories.", res);
    }
}