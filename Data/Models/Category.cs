using System.ComponentModel.DataAnnotations;

namespace NewsAggregator.Data.Models
{
	public class Category
	{
		public int Id { get; set; }

		[Required]
		[MaxLength(100)]
		public string Name { get; set; } = string.Empty;

		public ICollection<Article> Articles { get; set; } = new List<Article>();
	}
}