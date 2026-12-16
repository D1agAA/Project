using NewsAggregator.Data.Models;

namespace NewsAggregator.Data.Interfaces
{
	public interface INewsService
	{
		Task<IEnumerable<Article>> GetArticlesAsync(int? categoryId = null, int? sourceId = null, string? searchText = null);
		Task<Article?> GetArticleAsync(int id);
		Task<IEnumerable<Category>> GetCategoriesAsync();
		Task<IEnumerable<Source>> GetSourcesAsync();
		Task AddCategoryAsync(Category category);
		Task DeleteCategoryAsync(int id);
	}
}