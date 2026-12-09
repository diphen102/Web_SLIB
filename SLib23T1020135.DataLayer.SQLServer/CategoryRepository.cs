using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly DbHelper _dbHelper;

        public CategoryRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Category>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Categories";
            return await connection.QueryAsync<Category>(sql);
        }

        public async Task<Category?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Categories WHERE CategoryId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Category>(sql, new { Id = id });
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"SELECT CASE WHEN EXISTS (
                                    SELECT 1 FROM BookCategories WHERE CategoryId = @Id
                                    UNION ALL
                                    SELECT 1 FROM Categories WHERE ParentCategoryId = @Id
                                ) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Category entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Categories (CategoryName, ParentCategoryId, Description, IsActive)
                                VALUES (@CategoryName, @ParentCategoryId, @Description, @IsActive);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Category entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"UPDATE Categories
                                SET CategoryName = @CategoryName, ParentCategoryId = @ParentCategoryId,
                                    Description = @Description, IsActive = @IsActive
                                WHERE CategoryId = @CategoryId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Categories WHERE CategoryId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        public async Task<int> AddAsync(IEnumerable<Category> entities)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Categories (CategoryName, ParentCategoryId, Description, IsActive)
                                VALUES (@CategoryName, @ParentCategoryId, @Description, @IsActive)";
            return await connection.ExecuteAsync(sql, entities);
        }

        public async Task<int> DeleteAsync(IEnumerable<int> ids)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Categories WHERE CategoryId IN @Ids";
            return await connection.ExecuteAsync(sql, new { Ids = ids });
        }
    }
}