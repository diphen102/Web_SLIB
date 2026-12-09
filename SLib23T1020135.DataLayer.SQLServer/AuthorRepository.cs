using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class AuthorRepository : IAuthorRepository
    {
        private readonly DbHelper _dbHelper;

        public AuthorRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Author>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Authors";
            return await connection.QueryAsync<Author>(sql);
        }

        public async Task<Author?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Authors WHERE AuthorId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Author>(sql, new { Id = id });
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM BookAuthors WHERE AuthorId = @Id) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Author entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Authors (AuthorName, Biography, BirthDate, DeathDate, IsActive)
                                VALUES (@AuthorName, @Biography, @BirthDate, @DeathDate, @IsActive);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Author entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"UPDATE Authors
                                SET AuthorName = @AuthorName, Biography = @Biography, BirthDate = @BirthDate, 
                                    DeathDate = @DeathDate, IsActive = @IsActive
                                WHERE AuthorId = @AuthorId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Authors WHERE AuthorId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        public async Task<int> AddAsync(IEnumerable<Author> entities)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Authors (AuthorName, Biography, BirthDate, DeathDate, IsActive)
                                VALUES (@AuthorName, @Biography, @BirthDate, @DeathDate, @IsActive)";
            return await connection.ExecuteAsync(sql, entities);
        }

        public async Task<int> DeleteAsync(IEnumerable<int> ids)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Authors WHERE AuthorId IN @Ids";
            return await connection.ExecuteAsync(sql, new { Ids = ids });
        }
    }
}