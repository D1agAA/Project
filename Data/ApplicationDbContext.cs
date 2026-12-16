using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NewsAggregator.Data.Models;

namespace NewsAggregator.Data
{
    public class ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : IdentityDbContext<ApplicationUser>(options)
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
                new Article { Id = 1, Title = "Новый процессор от Intel", Content = "Intel представила новый процессор с революционной архитектурой, обещая двукратный прирост производительности.", PublishedAt = DateTime.Parse("2026-12-15T10:00:00"), SourceId = 1, CategoryId = 1 },
                new Article { Id = 2, Title = "Открытие на Марсе", Content = "Учёные обнаружили следы воды на поверхности Марса в кратере Езеро.", PublishedAt = DateTime.Parse("2026-12-14T12:30:00"), SourceId = 2, CategoryId = 2 },
                new Article { Id = 3, Title = "Чемпионат мира по футболу", Content = "Сборная вышла в финал чемпионата мира впервые за десятилетие.", PublishedAt = DateTime.Parse("2026-12-13T18:00:00"), SourceId = 3, CategoryId = 3 },
                new Article { Id = 4, Title = "Выборы в США", Content = "Президентские выборы в США пройдут в ноябре, обе партии наращивают кампании.", PublishedAt = DateTime.Parse("2026-12-12T09:15:00"), SourceId = 4, CategoryId = 4 },
                new Article { Id = 5, Title = "AI в медицине", Content = "Искусственный интеллект помогает диагностировать рак на ранних стадиях с точностью 94%.", PublishedAt = DateTime.Parse("2026-12-11T14:45:00"), SourceId = 1, CategoryId = 2 },
                new Article { Id = 6, Title = "Квантовый компьютер достиг нового рекорда", Content = "Команда исследователей объявила о создании квантового процессора со 1000 кубитами.", PublishedAt = DateTime.Parse("2026-12-15T08:00:00"), SourceId = 1, CategoryId = 1 },
                new Article { Id = 7, Title = "Электромобили обгоняют бензиновые", Content = "Впервые за историю продажи электромобилей превысили продажи авто с ДВС в Европе.", PublishedAt = DateTime.Parse("2026-12-14T16:20:00"), SourceId = 1, CategoryId = 1 },
                new Article { Id = 8, Title = "Новый вид динозавра найден в Аргентине", Content = "Палеонтологи описали травоядного гиганта возрастом 90 миллионов лет.", PublishedAt = DateTime.Parse("2026-12-13T11:00:00"), SourceId = 2, CategoryId = 2 },
                new Article { Id = 9, Title = "Терапия рака: прорыв года", Content = "Генная терапия CAR-T показала 80% эффективность в борьбе с лейкемией.", PublishedAt = DateTime.Parse("2026-12-12T13:40:00"), SourceId = 2, CategoryId = 2 },
                new Article { Id = 10, Title = "Олимпиада 2028: новые виды спорта", Content = "В программу Игр впервые войдут сквош и брейк-данс в расширенном формате.", PublishedAt = DateTime.Parse("2026-12-11T10:10:00"), SourceId = 3, CategoryId = 3 },
                new Article { Id = 11, Title = "Рекорд в марафоне", Content = "Кенийский бегун преодолел дистанцию за 1:58:23, обновив мировой рекорд.", PublishedAt = DateTime.Parse("2026-12-10T17:30:00"), SourceId = 3, CategoryId = 3 },
                new Article { Id = 12, Title = "Саммит G20: итоги", Content = "Лидеры стран договорились о новых климатических обязательствах до 2035 года.", PublishedAt = DateTime.Parse("2026-12-09T15:00:00"), SourceId = 4, CategoryId = 4 },
                new Article { Id = 13, Title = "Реформа пенсионной системы", Content = "Правительство предложило новый законопроект о пенсионном возрасте.", PublishedAt = DateTime.Parse("2026-12-08T09:45:00"), SourceId = 4, CategoryId = 4 },
                new Article { Id = 14, Title = "Премьера года в кино", Content = "Новый фильм режиссёра собрал рекордные сборы в первый уикенд.", PublishedAt = DateTime.Parse("2026-12-07T20:00:00"), SourceId = 1, CategoryId = 5 },
                new Article { Id = 15, Title = "Выставка современного искусства", Content = "В Москве открылась крупнейшая за 10 лет экспозиция абстракционизма.", PublishedAt = DateTime.Parse("2026-12-06T12:00:00"), SourceId = 2, CategoryId = 5 },
                new Article { Id = 16, Title = "Стартап привлёк $100 млн", Content = "Российская компания в сфере кибербезопасности закрыла раунд серии B.", PublishedAt = DateTime.Parse("2026-12-05T14:20:00"), SourceId = 1, CategoryId = 1 },
                new Article { Id = 17, Title = "Телепортация частиц удалась", Content = "Физики передали квантовое состояние на рекордное расстояние 1200 км.", PublishedAt = DateTime.Parse("2026-12-04T10:30:00"), SourceId = 2, CategoryId = 2 },
                new Article { Id = 18, Title = "Хоккей: старт сезона", Content = "КХЛ открыла новый сезон матчем между двумя топ-клубами.", PublishedAt = DateTime.Parse("2026-12-03T19:00:00"), SourceId = 3, CategoryId = 3 },
                new Article { Id = 19, Title = "Международные переговоры", Content = "Дипломаты встретились для обсуждения урегулирования конфликта.", PublishedAt = DateTime.Parse("2026-12-02T11:15:00"), SourceId = 4, CategoryId = 4 },
                new Article { Id = 20, Title = "Фестиваль музыки", Content = "Более 100 тысяч зрителей собрались на крупнейший открытый концерт.", PublishedAt = DateTime.Parse("2026-12-01T21:00:00"), SourceId = 1, CategoryId = 5 },
                new Article { Id = 21, Title = "Смартфон с батарейкой на неделю", Content = "Анонсирован прототип телефона с графеновым аккумулятором.", PublishedAt = DateTime.Parse("2026-11-30T09:00:00"), SourceId = 1, CategoryId = 1 },
                new Article { Id = 22, Title = "Экспедиция в Марианскую впадину", Content = "Подводный аппарат обнаружил три новых вида глубоководных существ.", PublishedAt = DateTime.Parse("2026-11-29T13:25:00"), SourceId = 2, CategoryId = 2 },
                new Article { Id = 23, Title = "Теннис: финал турнира", Content = "Первая ракетка мира выиграла пятый подряд титул.", PublishedAt = DateTime.Parse("2026-11-28T16:40:00"), SourceId = 3, CategoryId = 3 },
                new Article { Id = 24, Title = "Новый налог для бизнеса", Content = "Минфин объявил о введении прогрессивной шкалы налогообложения.", PublishedAt = DateTime.Parse("2026-11-27T10:50:00"), SourceId = 4, CategoryId = 4 },
                new Article { Id = 25, Title = "Реставрация исторического центра", Content = "Завершена реставрация здания XVIII века, открытого для посетителей.", PublishedAt = DateTime.Parse("2026-11-26T15:10:00"), SourceId = 2, CategoryId = 5 }
            );
        }
    }
}