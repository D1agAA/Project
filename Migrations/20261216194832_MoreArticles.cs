using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace NewsAggregator.Migrations
{
    /// <inheritdoc />
    public partial class MoreArticles : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Intel представила новый процессор с революционной архитектурой, обещая двукратный прирост производительности.", new DateTime(2026, 12, 15, 10, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Учёные обнаружили следы воды на поверхности Марса в кратере Езеро.", new DateTime(2026, 12, 14, 12, 30, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Сборная вышла в финал чемпионата мира впервые за десятилетие.", new DateTime(2026, 12, 13, 18, 0, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Президентские выборы в США пройдут в ноябре, обе партии наращивают кампании.", new DateTime(2026, 12, 12, 9, 15, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Искусственный интеллект помогает диагностировать рак на ранних стадиях с точностью 94%.", new DateTime(2026, 12, 11, 14, 45, 0, 0, DateTimeKind.Unspecified) });

            migrationBuilder.InsertData(
                table: "Articles",
                columns: new[] { "Id", "CategoryId", "Content", "PublishedAt", "SourceId", "Title" },
                values: new object[,]
                {
                    { 6, 1, "Команда исследователей объявила о создании квантового процессора со 1000 кубитами.", new DateTime(2026, 12, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), 1, "Квантовый компьютер достиг нового рекорда" },
                    { 7, 1, "Впервые за историю продажи электромобилей превысили продажи авто с ДВС в Европе.", new DateTime(2026, 12, 14, 16, 20, 0, 0, DateTimeKind.Unspecified), 1, "Электромобили обгоняют бензиновые" },
                    { 8, 2, "Палеонтологи описали травоядного гиганта возрастом 90 миллионов лет.", new DateTime(2026, 12, 13, 11, 0, 0, 0, DateTimeKind.Unspecified), 2, "Новый вид динозавра найден в Аргентине" },
                    { 9, 2, "Генная терапия CAR-T показала 80% эффективность в борьбе с лейкемией.", new DateTime(2026, 12, 12, 13, 40, 0, 0, DateTimeKind.Unspecified), 2, "Терапия рака: прорыв года" },
                    { 10, 3, "В программу Игр впервые войдут сквош и брейк-данс в расширенном формате.", new DateTime(2026, 12, 11, 10, 10, 0, 0, DateTimeKind.Unspecified), 3, "Олимпиада 2028: новые виды спорта" },
                    { 11, 3, "Кенийский бегун преодолел дистанцию за 1:58:23, обновив мировой рекорд.", new DateTime(2026, 12, 10, 17, 30, 0, 0, DateTimeKind.Unspecified), 3, "Рекорд в марафоне" },
                    { 12, 4, "Лидеры стран договорились о новых климатических обязательствах до 2035 года.", new DateTime(2026, 12, 9, 15, 0, 0, 0, DateTimeKind.Unspecified), 4, "Саммит G20: итоги" },
                    { 13, 4, "Правительство предложило новый законопроект о пенсионном возрасте.", new DateTime(2026, 12, 8, 9, 45, 0, 0, DateTimeKind.Unspecified), 4, "Реформа пенсионной системы" },
                    { 14, 5, "Новый фильм режиссёра собрал рекордные сборы в первый уикенд.", new DateTime(2026, 12, 7, 20, 0, 0, 0, DateTimeKind.Unspecified), 1, "Премьера года в кино" },
                    { 15, 5, "В Москве открылась крупнейшая за 10 лет экспозиция абстракционизма.", new DateTime(2026, 12, 6, 12, 0, 0, 0, DateTimeKind.Unspecified), 2, "Выставка современного искусства" },
                    { 16, 1, "Российская компания в сфере кибербезопасности закрыла раунд серии B.", new DateTime(2026, 12, 5, 14, 20, 0, 0, DateTimeKind.Unspecified), 1, "Стартап привлёк $100 млн" },
                    { 17, 2, "Физики передали квантовое состояние на рекордное расстояние 1200 км.", new DateTime(2026, 12, 4, 10, 30, 0, 0, DateTimeKind.Unspecified), 2, "Телепортация частиц удалась" },
                    { 18, 3, "КХЛ открыла новый сезон матчем между двумя топ-клубами.", new DateTime(2026, 12, 3, 19, 0, 0, 0, DateTimeKind.Unspecified), 3, "Хоккей: старт сезона" },
                    { 19, 4, "Дипломаты встретились для обсуждения урегулирования конфликта.", new DateTime(2026, 12, 2, 11, 15, 0, 0, DateTimeKind.Unspecified), 4, "Международные переговоры" },
                    { 20, 5, "Более 100 тысяч зрителей собрались на крупнейший открытый концерт.", new DateTime(2026, 12, 1, 21, 0, 0, 0, DateTimeKind.Unspecified), 1, "Фестиваль музыки" },
                    { 21, 1, "Анонсирован прототип телефона с графеновым аккумулятором.", new DateTime(2026, 11, 30, 9, 0, 0, 0, DateTimeKind.Unspecified), 1, "Смартфон с батарейкой на неделю" },
                    { 22, 2, "Подводный аппарат обнаружил три новых вида глубоководных существ.", new DateTime(2026, 11, 29, 13, 25, 0, 0, DateTimeKind.Unspecified), 2, "Экспедиция в Марианскую впадину" },
                    { 23, 3, "Первая ракетка мира выиграла пятый подряд титул.", new DateTime(2026, 11, 28, 16, 40, 0, 0, DateTimeKind.Unspecified), 3, "Теннис: финал турнира" },
                    { 24, 4, "Минфин объявил о введении прогрессивной шкалы налогообложения.", new DateTime(2026, 11, 27, 10, 50, 0, 0, DateTimeKind.Unspecified), 4, "Новый налог для бизнеса" },
                    { 25, 5, "Завершена реставрация здания XVIII века, открытого для посетителей.", new DateTime(2026, 11, 26, 15, 10, 0, 0, DateTimeKind.Unspecified), 2, "Реставрация исторического центра" }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 6);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 7);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 8);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 9);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 10);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 11);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 12);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 13);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 14);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 15);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 16);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 17);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 18);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 19);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 20);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 21);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 22);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 23);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 24);

            migrationBuilder.DeleteData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 25);

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 1,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Intel представила новый процессор с революционной архитектурой...", new DateTime(2026, 12, 15, 23, 42, 51, 880, DateTimeKind.Local).AddTicks(2718) });

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 2,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Ученые обнаружили следы воды на поверхности Марса...", new DateTime(2026, 12, 14, 23, 42, 51, 880, DateTimeKind.Local).AddTicks(2725) });

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 3,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Сборная России вышла в финал чемпионата мира...", new DateTime(2026, 12, 13, 23, 42, 51, 880, DateTimeKind.Local).AddTicks(2727) });

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 4,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Президентские выборы в США пройдут в ноябре...", new DateTime(2026, 12, 12, 23, 42, 51, 880, DateTimeKind.Local).AddTicks(2728) });

            migrationBuilder.UpdateData(
                table: "Articles",
                keyColumn: "Id",
                keyValue: 5,
                columns: new[] { "Content", "PublishedAt" },
                values: new object[] { "Искусственный интеллект помогает диагностировать рак на ранних стадиях...", new DateTime(2026, 12, 11, 23, 42, 51, 880, DateTimeKind.Local).AddTicks(2730) });
        }
    }
}
