using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Dapper;
using System.Data.SqlClient;

namespace NekoDAL
{
    public class DapperRepository<T> : IRepository<T> where T : IDomainObject, new()
    {
        private readonly string _connectionString;
        private readonly string _tableName;

        public DapperRepository(string connectionString, string tableName)
        {
            _connectionString = connectionString;
            _tableName = tableName;
        }

        public async Task<T> AddAsync(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var tableName = typeof(T).Name;
                var properties = typeof(T).GetProperties().Where(p => p.Name != "Id").ToArray();

                var columnNames = string.Join(", ", properties.Select(p => p.Name));
                var parameterNames = string.Join(", ", properties.Select(p => "@" + p.Name));

                var sql = $"INSERT INTO {tableName} ({columnNames}) VALUES ({parameterNames}); SELECT SCOPE_IDENTITY();";

                var id = await connection.ExecuteScalarAsync<int>(sql, entity);

                typeof(T).GetProperty("Id")?.SetValue(entity, id);

                return entity;
            }
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var tableName = typeof(T).Name;
                var sql = $"DELETE FROM {tableName} WHERE Id = @Id";

                var rowsAffected = await connection.ExecuteAsync(sql, new { Id = id });

                return rowsAffected > 0;
            }
        }

        public async Task<IEnumerable<T>> ReadAllAsync()
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var tableName = typeof(T).Name;
                var sql = $"SELECT * FROM {tableName}";

                return await connection.QueryAsync<T>(sql);
            }
        }

        public async Task<T> ReadByIdAsync(int id)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var tableName = typeof(T).Name;
                var sql = $"SELECT * FROM {tableName} WHERE Id = @Id";

                return await connection.QuerySingleOrDefaultAsync<T>(sql, new { Id = id });
            }
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            using (var connection = new SqlConnection(_connectionString))
            {
                await connection.OpenAsync();

                var tableName = typeof(T).Name;
                var properties = typeof(T).GetProperties().Where(p => p.Name != "Id").ToArray();

                var setClause = string.Join(", ", properties.Select(p => $"{p.Name} = @{p.Name}"));
                var sql = $"UPDATE {tableName} SET {setClause} WHERE Id = @Id";

                var rowsAffected = await connection.ExecuteAsync(sql, entity);

                return rowsAffected > 0;
            }
        }
       
        public void Add(T entity)
        {
            using var connection = new SqlConnection(_connectionString);
            var columns = GetColumns(entity);
            var columnNames = string.Join(", ", columns.Keys);
            var parameters = string.Join(", ", columns.Keys.Select(k => "@" + k));

            var sql = $"INSERT INTO {_tableName} ({columnNames}) VALUES ({parameters})";
            connection.Execute(sql, entity);
        }

        public void Delete(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = $"DELETE FROM {_tableName} WHERE ID = @Id";
            connection.Execute(sql, new { Id = id });
        }

        public List<T> ReadAll()
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = $"SELECT * FROM {_tableName}";
            return connection.Query<T>(sql).ToList();
        }

        public List<T> ReadAll(List<T> list)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = $"SELECT * FROM {_tableName}";
            return connection.Query<T>(sql).ToList();
        }

        public T ReadById(int id)
        {
            using var connection = new SqlConnection(_connectionString);
            var sql = $"SELECT * FROM {_tableName} WHERE ID = @Id";
            return connection.QuerySingleOrDefault<T>(sql, new { Id = id });
        }

        public void Update(T entity)
        {
            using var connection = new SqlConnection(_connectionString);
            var columns = GetColumns(entity);
            var setClause = string.Join(", ", columns.Keys.Where(k => k != "ID").Select(k => $"{k} = @{k}"));
            var sql = $"UPDATE {_tableName} SET {setClause} WHERE ID = @ID";
            connection.Execute(sql, entity);
        }

        // Вспомогательный метод: получает имена свойств (кроме служебных)
        private Dictionary<string, object> GetColumns(T entity)
        {
            return entity.GetType()
                .GetProperties()
                .Where(p => p.CanRead)
                .ToDictionary(p => p.Name, p => p.GetValue(entity) ?? DBNull.Value);
        }
    }
}
