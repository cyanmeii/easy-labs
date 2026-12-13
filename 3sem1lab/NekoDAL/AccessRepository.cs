using System;
using System.Collections.Generic;
using System.Data;
using Dapper;
using System.Data.OleDb;
using System.Threading.Tasks;

namespace NekoDAL
{

    public class AccessRepository<T> : IRepository<T> where T : IDomainObject, new()
    {
        private readonly string _connectionString;

        public AccessRepository(string connectionString)
        {
            _connectionString = connectionString;
        }

        public T Add(T entity)
        {
            using (var connection = new OleDbConnection(_connectionString))
            {
                connection.Open();

                var tableName = typeof(T).Name;
                var properties = typeof(T).GetProperties().Where(p => p.Name != "Id").ToArray();

                var columnNames = string.Join(", ", properties.Select(p => $"[{p.Name}]"));
                var parameterNames = string.Join(", ", properties.Select(p => $"?")); // OleDb использует ?

                // Для Access автоинкрементное поле возвращается через SELECT @@IDENTITY
                var sql = $"INSERT INTO [{tableName}] ({columnNames}) VALUES ({parameterNames}); SELECT @@IDENTITY;";

                var id = connection.QuerySingle<decimal>(sql, entity);
                typeof(T).GetProperty("Id")?.SetValue(entity, Convert.ToInt32(id));

                return entity;
            }
        }

        public bool Delete(int id)
        {
            using (var connection = new OleDbConnection(_connectionString))
            {
                connection.Open();
                var tableName = typeof(T).Name;
                var sql = $"DELETE FROM [{tableName}] WHERE Id = ?";
                var rowsAffected = connection.Execute(sql, new { Id = id });
                return rowsAffected > 0;
            }
        }

        public IEnumerable<T> ReadAll()
        {
            using (var connection = new OleDbConnection(_connectionString))
            {
                connection.Open();
                var tableName = typeof(T).Name;
                var sql = $"SELECT * FROM [{tableName}]";
                return connection.Query<T>(sql);
            }
        }

        public T ReadById(int id)
        {
            using (var connection = new OleDbConnection(_connectionString))
            {
                connection.Open();
                var tableName = typeof(T).Name;
                var sql = $"SELECT * FROM [{tableName}] WHERE Id = ?";
                return connection.QuerySingleOrDefault<T>(sql, new { Id = id });
            }
        }

        public bool Update(T entity)
        {
            using (var connection = new OleDbConnection(_connectionString))
            {
                connection.Open();
                var tableName = typeof(T).Name;
                var properties = typeof(T).GetProperties().Where(p => p.Name != "Id").ToArray();
                var setClause = string.Join(", ", properties.Select(p => $"[{p.Name}] = ?"));
                var sql = $"UPDATE [{tableName}] SET {setClause} WHERE Id = ?";

                // Важно: порядок параметров должен совпадать с порядком в SQL
                var paramList = new List<object>();
                foreach (var prop in properties)
                {
                    paramList.Add(prop.GetValue(entity));
                }
                paramList.Add(entity.ID); // последний параметр — Id

                var rowsAffected = connection.Execute(sql, paramList.ToArray());
                return rowsAffected > 0;
            }
        }

        // Если интерфейс требует async — придётся обернуть в Task.Run (не рекомендуется для продакшена, но допустимо для учебы)
        public Task<T> AddAsync(T entity) => Task.FromResult(Add(entity));
        public Task<bool> DeleteAsync(int id) => Task.FromResult(Delete(id));
        public Task<IEnumerable<T>> ReadAllAsync() => Task.FromResult(ReadAll());
        public Task<T> ReadByIdAsync(int id) => Task.FromResult(ReadById(id));
        public Task<bool> UpdateAsync(T entity) => Task.FromResult(Update(entity));
    }
}