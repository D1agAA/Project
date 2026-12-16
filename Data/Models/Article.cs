using System.ComponentModel.DataAnnotations;

namespace NewsAggregator.Data.Models
{
	public class Article
	{
		public int Id { get; set; }

		[Required]
		[MaxLength(200)]
		public string Title { get; set; } = string.Empty;

		[Required]
		public string Content { get; set; } = string.Empty;

		public DateTime PublishedAt { get; set; } = DateTime.Now;

		public int SourceId { get; set; }
		public Source? Source { get; set; }

		public int CategoryId { get; set; }
		public Category? Category { get; set; }
	}
}