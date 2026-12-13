using Microsoft.EntityFrameworkCore;
using NekoModel;

namespace NekoDAL
{
    /// <summary>
    /// Контекст базы данных EFC для работы с сущностью "Блюдо"
    /// Отвечает за подключение и отображение блюд на таблицы
    /// </summary>
    public class DishContext : DbContext
    {
        /// <summary>
        /// Коллекция блюд, отображаемая на таблицу в базе данных
        /// (для EntityRepository)
        /// </summary>
        public DbSet<Dish> Dishes { get; set; }

        /// <summary>
        /// Подключение к базе данных: Использует SQL Server LocalDB
        /// </summary>
        /// <param name="optionsBuilder">строка подключения БД</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=NekotakiaReworking;Integrated Security=True;Connect Timeout=30;Encrypt=True;Trust Server Certificate=False;Application Intent=ReadWrite;Multi Subnet Failover=False;Command Timeout=30");
        }
    }
}
