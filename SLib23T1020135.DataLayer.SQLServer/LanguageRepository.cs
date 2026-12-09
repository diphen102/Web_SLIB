using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class LanguageRepository : ILanguageRepository
    {
        private readonly DbHelper _dbHelper;

        public LanguageRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Language>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Languages";
            return await connection.QueryAsync<Language>(sql);
        }

        public async Task<Language?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Languages WHERE LanguageId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Language>(sql, new { Id = id });
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM Books WHERE LanguageId = @Id) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Language entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Languages (LanguageCode, LanguageName, IsActive)
                                VALUES (@LanguageCode, @LanguageName, @IsActive);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Language entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"UPDATE Languages
                                SET LanguageCode = @LanguageCode, LanguageName = @LanguageName, IsActive = @IsActive
                                WHERE LanguageId = @LanguageId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Languages WHERE LanguageId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        public async Task<int> AddAsync(IEnumerable<Language> entities)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Languages (LanguageCode, LanguageName, IsActive)
                                VALUES (@LanguageCode, @LanguageName, @IsActive)";
            return await connection.ExecuteAsync(sql, entities);
        }

        public async Task<int> DeleteAsync(IEnumerable<int> ids)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Languages WHERE LanguageId IN @Ids";
            return await connection.ExecuteAsync(sql, new { Ids = ids });
        }
    }
}