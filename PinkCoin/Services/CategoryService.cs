using Microsoft.EntityFrameworkCore;
using PinkCoin.Data;
using PinkCoin.Models;
using PinkCoin.Services.Interfaces;

namespace PinkCoin.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _db;

    public CategoryService(AppDbContext db) => _db = db;

    public async Task<List<Category>> GetCategoriesAsync(int userId, string? type = null)
    {
        var query = _db.Categories.Where(c => c.UserId == userId && c.IsActive);
        if (!string.IsNullOrEmpty(type))
            query = query.Where(c => c.Type == type);
        return await query.OrderBy(c => c.Name).ToListAsync();
    }

    public async Task<Category> CreateCategoryAsync(Category category)
    {
        category.CreatedAt = DateTime.UtcNow;
        _db.Categories.Add(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task<Category> UpdateCategoryAsync(Category category)
    {
        _db.Categories.Update(category);
        await _db.SaveChangesAsync();
        return category;
    }

    public async Task ArchiveCategoryAsync(int categoryId)
    {
        var cat = await _db.Categories.FindAsync(categoryId);
        if (cat != null)
        {
            cat.IsActive = false;
            await _db.SaveChangesAsync();
        }
    }

    public async Task<Dictionary<int, decimal>> GetCategoryTotalsAsync(int userId, int month, int year, string type)
        => await _db.Transactions
            .Include(t => t.Account)
            .Where(t => t.Account.UserId == userId && t.Type == type
                && t.TransactionDate.Month == month && t.TransactionDate.Year == year)
            .GroupBy(t => t.CategoryId)
            .ToDictionaryAsync(g => g.Key, g => g.Sum(t => t.Amount));
}
