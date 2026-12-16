using System.Collections.Generic;
using System.Threading.Tasks;
using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class BookRepository : IBookRepository
    {
        private readonly DbHelper _dbHelper;

        public BookRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        public async Task<(IEnumerable<BookDTO> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            int publisherId = 0,
            int languageId = 0,
            int categoryId = 0,
            bool? isActive = true)
        {
            using var connection = _dbHelper.GetConnection();

            var parameters = new
            {
                SearchValue = $"%{searchValue?.Trim()}%",
                HasSearch = !string.IsNullOrWhiteSpace(searchValue),
                PublisherId = publisherId,
                LanguageId = languageId,
                CategoryId = categoryId,
                IsActive = isActive,
                Offset = (page - 1) * pageSize,
                PageSize = pageSize
            };

            const string whereClause = @"
                WHERE (@IsActive IS NULL OR b.IsActive = @IsActive)
                  AND (@HasSearch = 0 
                       OR b.Title LIKE @SearchValue 
                       OR b.Subtitle LIKE @SearchValue 
                       OR EXISTS (
                           SELECT 1 FROM BookAuthors ba 
                           JOIN Authors a ON ba.AuthorId = a.AuthorId 
                           WHERE ba.BookId = b.BookId AND a.AuthorName LIKE @SearchValue
                       ))
                  AND (@PublisherId = 0 OR b.PublisherId = @PublisherId)
                  AND (@LanguageId = 0 OR b.LanguageId = @LanguageId)
                  AND (@CategoryId = 0 OR EXISTS (
                       SELECT 1 FROM BookCategories bc WHERE bc.BookId = b.BookId AND bc.CategoryId = @CategoryId
                  ))";

            string countSql = $@"
                SELECT COUNT(*)
                FROM Books b
                {whereClause};";

            string dataSql = $@"
                SELECT b.*,
                       ISNULL(p.PublisherName, N'') AS PublisherName,
                       ISNULL(l.LanguageName, N'') AS LanguageName,
                       ISNULL((
                           SELECT STRING_AGG(a.AuthorName, ', ') WITHIN GROUP (ORDER BY ba.AuthorOrder)
                           FROM BookAuthors ba
                           JOIN Authors a ON ba.AuthorId = a.AuthorId
                           WHERE ba.BookId = b.BookId
                       ), N'') AS AuthorNames,
                       ISNULL((
                           SELECT STRING_AGG(c.CategoryName, ', ')
                           FROM BookCategories bc
                           JOIN Categories c ON bc.CategoryId = c.CategoryId
                           WHERE bc.BookId = b.BookId
                       ), N'') AS CategoryNames,
                       (SELECT COUNT(*) FROM BookCopies cp WHERE cp.BookId = b.BookId) AS TotalCopies,
                       (SELECT COUNT(*) FROM BookCopies cp WHERE cp.BookId = b.BookId AND cp.CopyStatus = 'Available') AS AvailableCopies
                FROM Books b
                LEFT JOIN Publishers p ON b.PublisherId = p.PublisherId
                LEFT JOIN Languages l ON b.LanguageId = l.LanguageId
                {whereClause}
                ORDER BY b.BookId DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;";

            int totalCount = await connection.ExecuteScalarAsync<int>(countSql, parameters);
            var data = await connection.QueryAsync<BookDTO>(dataSql, parameters);

            return (data, totalCount);
        }

        public async Task<BookDTO?> GetAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT b.*,
                       ISNULL(p.PublisherName, N'') AS PublisherName,
                       ISNULL(l.LanguageName, N'') AS LanguageName,
                       (SELECT COUNT(*) FROM BookCopies cp WHERE cp.BookId = b.BookId) AS TotalCopies,
                       (SELECT COUNT(*) FROM BookCopies cp WHERE cp.BookId = b.BookId AND cp.CopyStatus = 'Available') AS AvailableCopies
                FROM Books b
                LEFT JOIN Publishers p ON b.PublisherId = p.PublisherId
                LEFT JOIN Languages l ON b.LanguageId = l.LanguageId
                WHERE b.BookId = @Id";
            return await connection.QueryFirstOrDefaultAsync<BookDTO>(sql, new { Id = id });
        }

        public async Task<int> AddAsync(Book entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                INSERT INTO Books (ISBN, Title, Subtitle, PublisherId, LanguageId, PublicationYear, Edition, Description, PageCount, CoverImagePath, IsActive, CreatedAt, UpdatedAt)
                VALUES (@ISBN, @Title, @Subtitle, @PublisherId, @LanguageId, @PublicationYear, @Edition, @Description, @PageCount, @CoverImagePath, @IsActive, @CreatedAt, @UpdatedAt);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<bool> UpdateAsync(Book entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                UPDATE Books
                SET ISBN = @ISBN, Title = @Title, Subtitle = @Subtitle, PublisherId = @PublisherId, 
                    LanguageId = @LanguageId, PublicationYear = @PublicationYear, Edition = @Edition, 
                    Description = @Description, PageCount = @PageCount, CoverImagePath = @CoverImagePath, 
                    IsActive = @IsActive, UpdatedAt = @UpdatedAt
                WHERE BookId = @BookId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> SoftDeleteAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                UPDATE Books 
                SET IsActive = 0, UpdatedAt = GETDATE() 
                WHERE BookId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        public async Task<bool> RestoreAsync(int id)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                UPDATE Books 
                SET IsActive = 1, UpdatedAt = GETDATE() 
                WHERE BookId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = id });
            return rows > 0;
        }

        #region BookAuthors

        public async Task<IEnumerable<BookAuthorDTO>> ListAuthorsAsync(int bookId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT ba.*, a.AuthorName
                FROM BookAuthors ba
                JOIN Authors a ON ba.AuthorId = a.AuthorId
                WHERE ba.BookId = @BookId
                ORDER BY ba.AuthorOrder ASC";
            return await connection.QueryAsync<BookAuthorDTO>(sql, new { BookId = bookId });
        }

        public async Task<bool> SyncAuthorsAsync(int bookId, IEnumerable<int> authorIds)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                await connection.ExecuteAsync(
                    "DELETE FROM BookAuthors WHERE BookId = @BookId",
                    new { BookId = bookId },
                    transaction);

                var distinctIds = authorIds?.Distinct().ToList() ?? new List<int>();
                if (distinctIds.Count > 0)
                {
                    const string insertSql = @"
                INSERT INTO BookAuthors (BookId, AuthorId, AuthorOrder)
                VALUES (@BookId, @AuthorId, @AuthorOrder)";

                    short order = 1;
                    foreach (var authorId in distinctIds)
                    {
                        await connection.ExecuteAsync(
                            insertSql,
                            new { BookId = bookId, AuthorId = authorId, AuthorOrder = order++ },
                            transaction);
                    }
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }
        public async Task<bool> SaveAuthorAsync(BookAuthor entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                IF EXISTS (SELECT 1 FROM BookAuthors WHERE BookId = @BookId AND AuthorId = @AuthorId)
                    UPDATE BookAuthors 
                    SET AuthorOrder = @AuthorOrder, Contribution = @Contribution
                    WHERE BookId = @BookId AND AuthorId = @AuthorId
                ELSE
                    INSERT INTO BookAuthors (BookId, AuthorId, AuthorOrder, Contribution)
                    VALUES (@BookId, @AuthorId, @AuthorOrder, @Contribution)";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<bool> DeleteAuthorAsync(int bookId, int authorId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM BookAuthors WHERE BookId = @BookId AND AuthorId = @AuthorId";
            var rows = await connection.ExecuteAsync(sql, new { BookId = bookId, AuthorId = authorId });
            return rows > 0;
        }

        #endregion

        #region BookCategories

        public async Task<IEnumerable<BookCategoryDTO>> ListCategoriesAsync(int bookId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT bc.*, c.CategoryName
                FROM BookCategories bc
                JOIN Categories c ON bc.CategoryId = c.CategoryId
                WHERE bc.BookId = @BookId
                ORDER BY c.CategoryName ASC";
            return await connection.QueryAsync<BookCategoryDTO>(sql, new { BookId = bookId });
        }

        public async Task<bool> AddCategoryAsync(BookCategory entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                IF NOT EXISTS (SELECT 1 FROM BookCategories WHERE BookId = @BookId AND CategoryId = @CategoryId)
                    INSERT INTO BookCategories (BookId, CategoryId) VALUES (@BookId, @CategoryId)";
            await connection.ExecuteAsync(sql, entity);
            return true;
        }

        public async Task<bool> SyncCategoriesAsync(int bookId, IEnumerable<int> categoryIds)
        {
            using var connection = _dbHelper.GetConnection();
            connection.Open();
            using var transaction = connection.BeginTransaction();
            try
            {
                await connection.ExecuteAsync(
                    "DELETE FROM BookCategories WHERE BookId = @BookId",
                    new { BookId = bookId },
                    transaction);

                var distinctIds = categoryIds?.Distinct().ToList() ?? new List<int>();
                if (distinctIds.Count > 0)
                {
                    const string insertSql = @"
                INSERT INTO BookCategories (BookId, CategoryId)
                VALUES (@BookId, @CategoryId)";

                    foreach (var categoryId in distinctIds)
                    {
                        await connection.ExecuteAsync(
                            insertSql,
                            new { BookId = bookId, CategoryId = categoryId },
                            transaction);
                    }
                }

                transaction.Commit();
                return true;
            }
            catch
            {
                transaction.Rollback();
                throw;
            }
        }

        public async Task<bool> DeleteCategoryAsync(int bookId, int categoryId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM BookCategories WHERE BookId = @BookId AND CategoryId = @CategoryId";
            var rows = await connection.ExecuteAsync(sql, new { BookId = bookId, CategoryId = categoryId });
            return rows > 0;
        }

        #endregion

        #region BookCopies

        public async Task<IEnumerable<BookCopyDTO>> ListCopiesAsync(int bookId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT cp.*,
                       ISNULL(loc.LocationName, N'') AS LocationName,
                       ISNULL(loc.LocationCode, N'') AS LocationCode
                FROM BookCopies cp
                LEFT JOIN Locations loc ON cp.LocationId = loc.LocationId
                WHERE cp.BookId = @BookId
                ORDER BY cp.BookCopyId DESC";
            return await connection.QueryAsync<BookCopyDTO>(sql, new { BookId = bookId });
        }

        public async Task<BookCopyDTO?> GetCopyAsync(int bookCopyId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT cp.*,
                       ISNULL(loc.LocationName, N'') AS LocationName,
                       ISNULL(loc.LocationCode, N'') AS LocationCode
                FROM BookCopies cp
                LEFT JOIN Locations loc ON cp.LocationId = loc.LocationId
                WHERE cp.BookCopyId = @Id";
            return await connection.QueryFirstOrDefaultAsync<BookCopyDTO>(sql, new { Id = bookCopyId });
        }

        public async Task<bool> ExistsBarcodeAsync(string barcode, int excludeCopyId = 0)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT CASE WHEN EXISTS (
                    SELECT 1 FROM BookCopies 
                    WHERE Barcode = @Barcode AND BookCopyId <> @ExcludeCopyId
                ) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Barcode = barcode, ExcludeCopyId = excludeCopyId });
        }

        public async Task<bool> CopyInUsedAsync(int bookCopyId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "SELECT CASE WHEN EXISTS (SELECT 1 FROM LoanItems WHERE BookCopyId = @Id) THEN 1 ELSE 0 END";
            return await connection.ExecuteScalarAsync<bool>(sql, new { Id = bookCopyId });
        }

        public async Task<int> AddCopyAsync(BookCopy entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                INSERT INTO BookCopies (BookId, Barcode, LocationId, AcquisitionDate, AcquisitionPrice, CopyCondition, CopyStatus, Notes)
                VALUES (@BookId, @Barcode, @LocationId, @AcquisitionDate, @AcquisitionPrice, @CopyCondition, @CopyStatus, @Notes);
                SELECT CAST(SCOPE_IDENTITY() AS INT);";
            return await connection.ExecuteScalarAsync<int>(sql, entity);
        }

        public async Task<int> AddCopiesBatchAsync(IEnumerable<BookCopy> entities)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                INSERT INTO BookCopies (BookId, Barcode, LocationId, AcquisitionDate, AcquisitionPrice, CopyCondition, CopyStatus, Notes)
                VALUES (@BookId, @Barcode, @LocationId, @AcquisitionDate, @AcquisitionPrice, @CopyCondition, @CopyStatus, @Notes);";
            return await connection.ExecuteAsync(sql, entities);
        }

        public async Task<bool> UpdateCopyAsync(BookCopy entity)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                UPDATE BookCopies
                SET Barcode = @Barcode,
                    LocationId = @LocationId,
                    AcquisitionDate = @AcquisitionDate,
                    AcquisitionPrice = @AcquisitionPrice,
                    CopyCondition = @CopyCondition,
                    CopyStatus = @CopyStatus,
                    Notes = @Notes
                WHERE BookCopyId = @BookCopyId";
            var rows = await connection.ExecuteAsync(sql, entity);
            return rows > 0;
        }

        public async Task<int> UpdateCopiesBatchAsync(
            IEnumerable<int> copyIds,
            bool updateLocation,
            int? locationId,
            string? copyCondition,
            string? copyStatus,
            bool updateNotes,
            string? notes)
        {
            var ids = copyIds.Distinct().ToList();
            if (ids.Count == 0) return 0;

            var setClauses = new List<string>();
            var parameters = new DynamicParameters();
            parameters.Add("CopyIds", ids);

            if (updateLocation)
            {
                setClauses.Add("LocationId = @LocationId");
                parameters.Add("LocationId", locationId);
            }
            if (!string.IsNullOrWhiteSpace(copyCondition))
            {
                setClauses.Add("CopyCondition = @CopyCondition");
                parameters.Add("CopyCondition", copyCondition);
            }
            if (!string.IsNullOrWhiteSpace(copyStatus))
            {
                setClauses.Add("CopyStatus = @CopyStatus");
                parameters.Add("CopyStatus", copyStatus);
            }
            if (updateNotes)
            {
                setClauses.Add("Notes = @Notes");
                parameters.Add("Notes", notes);
            }

            if (setClauses.Count == 0) return 0;

            string sql = $@"
                UPDATE BookCopies
                SET {string.Join(", ", setClauses)}
                WHERE BookCopyId IN @CopyIds";

            using var connection = _dbHelper.GetConnection();
            return await connection.ExecuteAsync(sql, parameters);
        }

        public async Task<bool> DeleteCopyAsync(int bookCopyId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = "DELETE FROM BookCopies WHERE BookCopyId = @Id";
            var rows = await connection.ExecuteAsync(sql, new { Id = bookCopyId });
            return rows > 0;
        }

        #endregion
    }
}