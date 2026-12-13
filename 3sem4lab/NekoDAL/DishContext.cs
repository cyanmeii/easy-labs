using Microsoft.EntityFrameworkCore;
using NekoModel;

namespace NekoDAL
{
    /// <summary>
    /// Контекст базы данных EFC
    /// </summary>
    public class DishContext : DbContext
    {
        /// <summary>
        /// Коллекция блюд, отображаемая на таблицу в базе данных
        /// (для EntityRepository)
        /// </summary>
        public DbSet<Dish> Dishes { get; set; }

        /// <summary>
        /// Подключение к базе данных: Использует SQL Server LocalDB с относительным путём
        /// </summary>
        /// <param name="optionsBuilder">конфигурация подключения</param>
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
                string dbPath = Path.Combine(
                    Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                    "NekoTalia", "NekotaliaDatabase.mdf");

                Directory.CreateDirectory(Path.GetDirectoryName(dbPath)!);
                
                string connectionString = $@"Data Source=(LocalDB)\MSSQLLocalDB;
                    AttachDbFilename={dbPath};
                    Initial Catalog=NekotaliaDatabase;
                    Integrated Security=True;
                    Connect Timeout=30;
                    Encrypt=False;
                    TrustServerCertificate=True";

                optionsBuilder.UseSqlServer(connectionString);
            }
        }
    }
}