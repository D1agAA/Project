using System.ComponentModel.DataAnnotations;

namespace NewsAggregator.Data.Models
{
    public class Source
    {
        public int Id { get; set; }

        [Required]
        [MaxLength(100)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(200)]
        public string? Url { get; set; }

        public ICollection<Article> Articles { get; set; } = new List<Article>();
    }
}