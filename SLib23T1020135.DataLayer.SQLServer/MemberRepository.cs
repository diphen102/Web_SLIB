using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class MemberRepository : IMemberRepository
    {
        private readonly DbHelper _dbHelper;

        public MemberRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<(IEnumerable<MemberDTO> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            int memberTypeId = 0,
            string memberStatus = "")
        {
            using var connection = _dbHelper.GetConnection();

            var parameters = new
            {
                SearchValue = $"%{searchValue?.Trim()}%",
                HasSearch = !string.IsNullOrWhiteSpace(searchValue),
                MemberTypeId = memberTypeId,
                MemberStatus = memberStatus?.Trim() ?? "",
                Offset = (page - 1) * pageSize,
                PageSize = pageSize
            };

            const string whereClause = @"
                WHERE (@HasSearch = 0 OR m.FullName LIKE @SearchValue)
                  AND (@MemberTypeId = 0 OR m.MemberTypeId = @MemberTypeId)
                  AND (@MemberStatus = '' OR m.MemberStatus = @MemberStatus)";

            string countSql = $@"
                SELECT COUNT(*)
                FROM Members m
                {whereClause};";

            string dataSql = $@"
                SELECT m.*, mt.TypeName
                FROM Members m
                LEFT JOIN MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                {whereClause}
                ORDER BY m.MemberId DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            int totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
            var data = await connection.QueryAsync<MemberDTO>(dataSql, parameters);

            return (data, totalCount);
        }

        public async Task<MemberDTO?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT m.*, mt.TypeName
                FROM Members m
                LEFT JOIN MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                WHERE m.MemberId = @Id";
            return await connection.QueryFirstOrDefaultAsync<MemberDTO>(sql, new { Id = id });
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM Loans WHERE MemberId = @Id) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<bool> ExistsMemberCodeAsync(string memberCode, int excludeMemberId = 0)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM Members 
                    WHERE MemberCode = @MemberCode AND MemberId <> @ExcludeMemberId
                ) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { MemberCode = memberCode, ExcludeMemberId = excludeMemberId });
        }

        public async Task<int> AddAsync(Member entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                INSERT INTO Members (MemberCode, MemberTypeId, FullName, DateOfBirth, Gender, Email, Phone, Address, Organization, RegisteredAt, ExpiredAt, MemberStatus, Notes)
                VALUES (@MemberCode, @MemberTypeId, @FullName, @DateOfBirth, @Gender, @Email, @Phone, @Address, @Organization, @RegisteredAt, @ExpiredAt, @MemberStatus, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Member entity)
        {
            using var connection = _dbHelper.GetConnection();
            // Tuyệt đối không cập nhật ExpiredAt và MemberStatus ở hàm cập nhật thông tin cá nhân
            const string sql = @"
                UPDATE Members
                SET MemberCode = @MemberCode,
                    MemberTypeId = @MemberTypeId,
                    FullName = @FullName,
                    DateOfBirth = @DateOfBirth,
                    Gender = @Gender,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address,
                    Organization = @Organization,
                    RegisteredAt = @RegisteredAt,
                    Notes = @Notes
                WHERE MemberId = @MemberId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> UpdateStatusAsync(int memberId, string status)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "UPDATE Members SET MemberStatus = @Status WHERE MemberId = @MemberId";
            var rows = await connection.ExecuteAsync(sql, new { MemberId = memberId, Status = status });
            return rows > 0;
        }

        public async Task<bool> RenewCardAsync(int memberId, DateTime newExpiredAt)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                UPDATE Members 
                SET ExpiredAt = @NewExpiredAt,
                    MemberStatus = CASE WHEN MemberStatus = 'Expired' THEN 'Active' ELSE MemberStatus END
                WHERE MemberId = @MemberId";
            var rows = await connection.ExecuteAsync(sql, new { MemberId = memberId, NewExpiredAt = newExpiredAt });
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Members WHERE MemberId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }
    }
}