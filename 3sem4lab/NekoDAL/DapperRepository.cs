using Dapper;
using Microsoft.Data.SqlClient;
using NekoModel;

namespace NekoDAL
{
    /// <summary>
    /// класс, реализующий Dapper - с опорой на конкретный репозиторий
    /// </summary>
    public class DapperRepository : IRepository<Dish>
    {
        private const string _connectionString = @"Data Source=(LocalDB)\MSSQLLocalDB;AttachDbFilename=C:\Users\admin\source\repos\NekoTaliaRemake-3f95b82c482ca3850f8796a973412c96e12a71a4\NekoDAL\NekotaliaDatabase.mdf;Integrated Security=True";

        /// <summary>
        /// добавление блюда в базу данных
        /// </summary>
        public Dish Add(Dish entity)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"INSERT INTO Dishes (Name, Price, Ingredients, TimeForPreparing, Calories, Cuisine)
                VALUES (@Name, @Price, @Ingredients, @TimeForPreparing, @Calories, @Cuisine);
                SELECT CAST(SCOPE_IDENTITY() as int);";

            var id = connection.QuerySingle<int>(sql, entity);
            entity.ID = id;
            return entity;
        }

        /// <summary>
        /// удаление блюда из базы данных по выделенному ID
        /// </summary>
        /// <param name="id">id блюда</param>
        /// <returns>успех/неудача удаления</returns>
        public bool Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.Execute("DELETE FROM Dishes WHERE ID = @Id", new { Id = id }) > 0;
        }

        /// <summary>
        /// считывание всех сведений по блюдам
        /// </summary>
        /// <returns>список блюд</returns>
        public List<Dish> ReadAll()
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.Query<Dish>("SELECT * FROM Dishes").ToList();
        }

        /// <summary>
        /// чтение данных определенного блюда
        /// </summary>
        /// <param name="id">id блюда</param>
        /// <returns>сведения о конкретном блюде</returns>
        public Dish ReadById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            return connection.QuerySingleOrDefault<Dish>("SELECT * FROM Dishes WHERE ID = @Id", new { Id = id });
        }

        /// <summary>
        /// обновление сведений о блюде
        /// </summary>
        /// <param name="entity"></param>
        /// <returns>успех/неудача</returns>
        public bool Update(Dish entity)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = @"UPDATE Dishes SET Name = @Name, Price = @Price, Ingredients = @Ingredients,
                TimeForPreparing = @TimeForPreparing, Calories = @Calories, Cuisine = @Cuisine
                WHERE ID = @ID";
            return connection.Execute(sql, entity) > 0;
        }
    }
}