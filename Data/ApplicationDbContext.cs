using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsAggregator.Data.Models;

namespace NewsAggregator.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext(options)
    {
        public DbSet<Article> Articles { get; set; }
        public DbSet<Category> Categories { get; set; }
        public DbSet<Source> Sources { get; set; }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Технологии" },
                new Category { Id = 2, Name = "Наука" },
                new Category { Id = 3, Name = "Спорт" },
                new Category { Id = 4, Name = "Политика" },
                new Category { Id = 5, Name = "Культура" }
            );

            builder.Entity<Source>().HasData(
                new Source { Id = 1, Name = "TechNews", Url = "https://technews.example.com" },
                new Source { Id = 2, Name = "ScienceDaily", Url = "https://sciencedaily.example.com" },
                new Source { Id = 3, Name = "SportExpress", Url = "https://sportexpress.example.com" },
                new Source { Id = 4, Name = "PolitNews", Url = "https://politnews.example.com" }
            );

            builder.Entity<Article>().HasData(
                new Article { Id = 1, Title = "Новый процессор от Intel", Content = "Intel представила новый процессор с революционной архитектурой...", PublishedAt = DateTime.Now.AddDays(-1), SourceId = 1, CategoryId = 1 },
                new Article { Id = 2, Title = "Открытие на Марсе", Content = "Ученые обнаружили следы воды на поверхности Марса...", PublishedAt = DateTime.Now.AddDays(-2), SourceId = 2, CategoryId = 2 },
                new Article { Id = 3, Title = "Чемпионат мира по футболу", Content = "Сборная России вышла в финал чемпионата мира...", PublishedAt = DateTime.Now.AddDays(-3), SourceId = 3, CategoryId = 3 },
                new Article { Id = 4, Title = "Выборы в США", Content = "Президентские выборы в США пройдут в ноябре...", PublishedAt = DateTime.Now.AddDays(-4), SourceId = 4, CategoryId = 4 },
                new Article { Id = 5, Title = "AI в медицине", Content = "Искусственный интеллект помогает диагностировать рак на ранних стадиях...", PublishedAt = DateTime.Now.AddDays(-5), SourceId = 1, CategoryId = 2 }
            );
        }
    }
}