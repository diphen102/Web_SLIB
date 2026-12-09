using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class LocationRepository : ILocationRepository
    {
        private readonly DbHelper _dbHelper;

        public LocationRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<IEnumerable<Location>> ListAsync()
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Locations";
            return await connection.QueryAsync<Location>(sql);
        }

        public async Task<Location?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT * FROM Locations WHERE LocationId = @Id";
            return await connection.QueryFirstOrDefaultAsync<Location>(sql, new { Id = id });
        }

        public async Task<bool> InUsedAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM BookCopies WHERE LocationId = @Id) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Location entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Locations (LocationCode, LocationName, Floor, Room, Shelf, Description, IsActive)
                                VALUES (@LocationCode, @LocationName, @Floor, @Room, @Shelf, @Description, @IsActive);
                                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Location entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"UPDATE Locations
                                SET LocationCode = @LocationCode, LocationName = @LocationName, Floor = @Floor,
                                    Room = @Room, Shelf = @Shelf, Description = @Description, IsActive = @IsActive
                                WHERE LocationId = @LocationId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Locations WHERE LocationId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        public async Task<int> AddAsync(IEnumerable<Location> entities)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"INSERT INTO Locations (LocationCode, LocationName, Floor, Room, Shelf, Description, IsActive)
                                VALUES (@LocationCode, @LocationName, @Floor, @Room, @Shelf, @Description, @IsActive)";
            return await connection.ExecuteAsync(sql, entities);
        }

        public async Task<int> DeleteAsync(IEnumerable<int> ids)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM Locations WHERE LocationId IN @Ids";
            return await connection.ExecuteAsync(sql, new { Ids = ids });
        }
    }
}