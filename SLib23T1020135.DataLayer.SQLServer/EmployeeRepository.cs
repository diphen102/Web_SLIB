using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class EmployeeRepository : IEmployeeRepository
    {
        private readonly DbHelper _dbHelper;

        public EmployeeRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<(IEnumerable<Employee> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            bool? isWorking = null)
        {
            using var connection = _dbHelper.GetConnection();

            var parameters = new
            {
                SearchValue = $"%{searchValue?.Trim()}%",
                HasSearch = !string.IsNullOrWhiteSpace(searchValue),
                IsWorking = isWorking,
                Offset = (page - 1) * pageSize,
                PageSize = pageSize
            };

            const string whereClause = @"
                WHERE (@HasSearch = 0 
                       OR (LastName + ' ' + FirstName) LIKE @SearchValue 
                       OR Email LIKE @SearchValue 
                       OR Phone LIKE @SearchValue)
                  AND (@IsWorking IS NULL OR IsWorking = @IsWorking)";

            string countSql = $@"
                SELECT COUNT(*)
                FROM Employees
                {whereClause};";

            string dataSql = $@"
                SELECT EmployeeId, FirstName, LastName, DateOfBirth, Email, Phone, Address, IsWorking
                FROM Employees
                {whereClause}
                ORDER BY EmployeeId DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            int totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
            var data = await connection.QueryAsync<Employee>(dataSql, parameters);

            return (data, totalCount);
        }

        public async Task<Employee?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Employees WHERE EmployeeId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { Id = id });
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM Loans WHERE EmployeeId = @Id) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<bool> ExistsEmailAsync(string email, int excludeEmployeeId = 0)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM Employees 
                    WHERE Email = @Email AND EmployeeId <> @ExcludeEmployeeId
                ) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Email = email, ExcludeEmployeeId = excludeEmployeeId });
        }

        public async Task<int> AddAsync(Employee entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                INSERT INTO Employees (FirstName, LastName, DateOfBirth, Email, Phone, Address, Password, IsWorking)
                VALUES (@FirstName, @LastName, @DateOfBirth, @Email, @Phone, @Address, @Password, @IsWorking);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Employee entity)
        {
            using var connection = _dbHelper.GetConnection();
            // Tuyệt đối không cập nhật Password và IsWorking ở hàm cập nhật thông tin cá nhân
            const string sql = @"
                UPDATE Employees
                SET FirstName = @FirstName,
                    LastName = @LastName,
                    DateOfBirth = @DateOfBirth,
                    Email = @Email,
                    Phone = @Phone,
                    Address = @Address
                WHERE EmployeeId = @EmployeeId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> UpdateStatusAsync(int employeeId, bool isWorking)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "UPDATE Employees SET IsWorking = @IsWorking WHERE EmployeeId = @EmployeeId";
            var rows = await connection.ExecuteAsync(sql, new { EmployeeId = employeeId, IsWorking = isWorking });
            return rows > 0;
        }

        public async Task<Employee?> AuthorizeAsync(string email, string password)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT * FROM Employees 
                WHERE Email = @Email AND Password = @Password AND IsWorking = 1";
            return await connection.QueryFirstOrDefaultAsync<Employee>(sql, new { Email = email, Password = password });
        }

        public async Task<bool> ResetPasswordAsync(int employeeId, string newPassword)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "UPDATE Employees SET Password = @Password WHERE EmployeeId = @EmployeeId";
            var rows = await connection.ExecuteAsync(sql, new { EmployeeId = employeeId, Password = newPassword });
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Employees WHERE EmployeeId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }
    }
}