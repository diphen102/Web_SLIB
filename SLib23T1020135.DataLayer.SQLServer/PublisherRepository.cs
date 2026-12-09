using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class PublisherRepository : IPublisherRepository
    {
        private readonly DbHelper _dbHelper;

        public PublisherRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Publisher>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Publishers";
            return await connection.QueryAsync<Publisher>(sql);
        }

        public async Task<Publisher?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Publishers WHERE PublisherId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Publisher>(sql, new { Id = id });
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM Books WHERE PublisherId = @Id) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Publisher entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Publishers (PublisherName, Address, Phone, Email, Website, IsActive, CreatedAt)
                                VALUES (@PublisherName, @Address, @Phone, @Email, @Website, @IsActive, @CreatedAt);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Publisher entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"UPDATE Publishers
                                SET PublisherName = @PublisherName, Address = @Address, Phone = @Phone,
                                    Email = @Email, Website = @Website, IsActive = @IsActive
                                WHERE PublisherId = @PublisherId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Publishers WHERE PublisherId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        public async Task<int> AddAsync(IEnumerable<Publisher> entities)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Publishers (PublisherName, Address, Phone, Email, Website, IsActive, CreatedAt)
                                VALUES (@PublisherName, @Address, @Phone, @Email, @Website, @IsActive, @CreatedAt)";
            return await connection.ExecuteAsync(sql, entities);
        }

        public async Task<int> DeleteAsync(IEnumerable<int> ids)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Publishers WHERE PublisherId IN @Ids";
            return await connection.ExecuteAsync(sql, new { Ids = ids });
        }
    }
}