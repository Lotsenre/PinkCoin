using PinkCoin.Models;

namespace PinkCoin.Services.Interfaces;

public interface ICategoryService
{
    Task<List<Category>> GetCategoriesAsync(int userId, string? type = null);
    Task<Category> CreateCategoryAsync(Category category);
    Task<Category> UpdateCategoryAsync(Category category);
    Task ArchiveCategoryAsync(int categoryId);
    Task<Dictionary<int, decimal>> GetCategoryTotalsAsync(int userId, int month, int year, string type = "expense");
}
