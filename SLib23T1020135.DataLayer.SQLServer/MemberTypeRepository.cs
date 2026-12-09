using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class MemberTypeRepository : IMemberTypeRepository
    {
        private readonly DbHelper _dbHelper;

        public MemberTypeRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<MemberType>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM MemberTypes";
            return await connection.QueryAsync<MemberType>(sql);
        }

        public async Task<MemberType?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM MemberTypes WHERE MemberTypeId = @Id";
            return await connection.QueryFirstOrDefaultAsync<MemberType>(sql, new { Id = id });
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM Members WHERE MemberTypeId = @Id) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(MemberType entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO MemberTypes (TypeName, MaxActiveLoans, LoanPeriodDays, MaxRenewals, IsActive)
                                VALUES (@TypeName, @MaxActiveLoans, @LoanPeriodDays, @MaxRenewals, @IsActive);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(MemberType entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"UPDATE MemberTypes
                                SET TypeName = @TypeName, MaxActiveLoans = @MaxActiveLoans,
                                    LoanPeriodDays = @LoanPeriodDays, MaxRenewals = @MaxRenewals, IsActive = @IsActive
                                WHERE MemberTypeId = @MemberTypeId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM MemberTypes WHERE MemberTypeId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        public async Task<int> AddAsync(IEnumerable<MemberType> entities)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO MemberTypes (TypeName, MaxActiveLoans, LoanPeriodDays, MaxRenewals, IsActive)
                                VALUES (@TypeName, @MaxActiveLoans, @LoanPeriodDays, @MaxRenewals, @IsActive)";
            return await connection.ExecuteAsync(sql, entities);
        }

        public async Task<int> DeleteAsync(IEnumerable<int> ids)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM MemberTypes WHERE MemberTypeId IN @Ids";
            return await connection.ExecuteAsync(sql, new { Ids = ids });
        }
    }
}