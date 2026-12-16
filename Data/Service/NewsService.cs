using Microsoft.EntityFrameworkCore;
using NewsAggregator.Data.Interfaces;
using NewsAggregator.Data.Models;

namespace NewsAggregator.Data.Service
{
    public class NewsService(ApplicationDbContext context) : INewsService
    {
        public async Task<IEnumerable<Article>> GetArticlesAsync(int? categoryId = null, int? sourceId = null, string? searchText = null)
        {
            var query = context.Articles
                .Include(a => a.Source)
                .Include(a => a.Category)
                .AsQueryable();

            if (categoryId.HasValue)
                query = query.Where(a => a.CategoryId == categoryId.Value);

            if (sourceId.HasValue)
                query = query.Where(a => a.SourceId == sourceId.Value);

            if (!string.IsNullOrEmpty(searchText))
                query = query.Where(a => a.Title.Contains(searchText) || a.Content.Contains(searchText));

            return await query.OrderByDescending(a => a.PublishedAt).ToListAsync();
        }

        public async Task<Article?> GetArticleAsync(int id)
        {
            return await context.Articles
                .Include(a => a.Source)
                .Include(a => a.Category)
                .FirstOrDefaultAsync(a => a.Id == id);
        }

        public async Task<IEnumerable<Category>> GetCategoriesAsync()
        {
            return await context.Categories.ToListAsync();
        }

        public async Task<IEnumerable<Source>> GetSourcesAsync()
        {
            return await context.Sources.ToListAsync();
        }

        public async Task AddCategoryAsync(Category category)
        {
            context.Categories.Add(category);
            await context.SaveChangesAsync();
        }

        public async Task DeleteCategoryAsync(int id)
        {
            var category = await context.Categories.FindAsync(id);
            if (category != null)
            {
                context.Categories.Remove(category);
                await context.SaveChangesAsync();
            }
        }
    }
}