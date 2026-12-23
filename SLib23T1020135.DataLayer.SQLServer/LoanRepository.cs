using Dapper;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SLib23T1020135.DataLayer.SQLServer
{
    public class LoanRepository : ILoanRepository
    {
        private readonly DbHelper _dbHelper;

        public LoanRepository(DbHelper dbHelper)
        {
            _dbHelper = dbHelper;
        }

        #region 1. Danh sách & Chi tiết phiếu mượn

        public async Task<(IEnumerable<LoanDTO> Data, int TotalCount)> ListLoansAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            string statusFilter = "All")
        {
            using var connection = _dbHelper.GetConnection();
            var parameters = new DynamicParameters();
            var conditions = new List<string>();

            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                conditions.Add("(l.LoanCode LIKE @SearchValue OR m.MemberCode LIKE @SearchValue OR m.FullName LIKE @SearchValue)");
                parameters.Add("SearchValue", $"%{searchValue.Trim()}%");
            }

            if (statusFilter == "Overdue")
            {
                conditions.Add("l.LoanStatus = 'Active' AND ISNULL(st.OverdueItems, 0) > 0");
            }
            else if (!string.IsNullOrWhiteSpace(statusFilter) && statusFilter != "All")
            {
                conditions.Add("l.LoanStatus = @LoanStatus");
                parameters.Add("LoanStatus", statusFilter);
            }

            string whereClause = conditions.Count > 0
                ? "WHERE " + string.Join(" AND ", conditions)
                : string.Empty;

            parameters.Add("Offset", (page - 1) * pageSize);
            parameters.Add("PageSize", pageSize);

            string sql = $@"
                SELECT l.*,
                       m.MemberCode,
                       m.FullName AS MemberName,
                       m.MemberStatus,
                       m.ExpiredAt AS MemberExpiredAt,
                       ISNULL(m.Phone, '') AS MemberPhone,
                       ISNULL(LTRIM(RTRIM(e.LastName + N' ' + e.FirstName)), N'Quản trị viên') AS EmployeeName,
                       ISNULL(st.TotalItems, 0) AS TotalItems,
                       ISNULL(st.UnreturnedItems, 0) AS UnreturnedItems,
                       ISNULL(st.OverdueItems, 0) AS OverdueItems
                FROM Loans l
                INNER JOIN Members m ON l.MemberId = m.MemberId
                LEFT JOIN Employees e ON l.EmployeeId = e.EmployeeId
                OUTER APPLY (
                    SELECT COUNT(1) AS TotalItems,
                           SUM(CASE WHEN li.ItemStatus = 'Borrowed' THEN 1 ELSE 0 END) AS UnreturnedItems,
                           SUM(CASE WHEN li.ItemStatus = 'Borrowed' AND CAST(li.DueAt AS DATE) < CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS OverdueItems
                    FROM LoanItems li
                    WHERE li.LoanId = l.LoanId
                ) st
                {whereClause}
                ORDER BY l.LoanId DESC
                OFFSET @Offset ROWS FETCH NEXT @PageSize ROWS ONLY;

                SELECT COUNT(1)
                FROM Loans l
                INNER JOIN Members m ON l.MemberId = m.MemberId
                OUTER APPLY (
                    SELECT SUM(CASE WHEN li.ItemStatus = 'Borrowed' AND CAST(li.DueAt AS DATE) < CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS OverdueItems
                    FROM LoanItems li
                    WHERE li.LoanId = l.LoanId
                ) st
                {whereClause};";

            using var multi = await connection.QueryMultipleAsync(sql, parameters);
            var data = (await multi.ReadAsync<LoanDTO>()).ToList();
            int totalCount = await multi.ReadFirstAsync<int>();

            return (data, totalCount);
        }

        public async Task<LoanDTO?> GetLoanAsync(int loanId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT l.*,
                       m.MemberCode,
                       m.FullName AS MemberName,
                       m.MemberStatus,
                       m.ExpiredAt AS MemberExpiredAt,
                       ISNULL(m.Phone, '') AS MemberPhone,
                       ISNULL(LTRIM(RTRIM(e.LastName + N' ' + e.FirstName)), N'Quản trị viên') AS EmployeeName,
                       ISNULL(st.TotalItems, 0) AS TotalItems,
                       ISNULL(st.UnreturnedItems, 0) AS UnreturnedItems,
                       ISNULL(st.OverdueItems, 0) AS OverdueItems
                FROM Loans l
                INNER JOIN Members m ON l.MemberId = m.MemberId
                LEFT JOIN Employees e ON l.EmployeeId = e.EmployeeId
                OUTER APPLY (
                    SELECT COUNT(1) AS TotalItems,
                           SUM(CASE WHEN li.ItemStatus = 'Borrowed' THEN 1 ELSE 0 END) AS UnreturnedItems,
                           SUM(CASE WHEN li.ItemStatus = 'Borrowed' AND CAST(li.DueAt AS DATE) < CAST(GETDATE() AS DATE) THEN 1 ELSE 0 END) AS OverdueItems
                    FROM LoanItems li
                    WHERE li.LoanId = l.LoanId
                ) st
                WHERE l.LoanId = @LoanId;";

            return await connection.QueryFirstOrDefaultAsync<LoanDTO>(sql, new { LoanId = loanId });
        }

        public async Task<IEnumerable<LoanItemDTO>> ListLoanItemsAsync(int loanId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT li.*,
                       bc.BookId,
                       bc.Barcode,
                       bc.CopyCondition,
                       bc.AcquisitionPrice,
                       b.Title AS BookTitle,
                       b.ISBN,
                       ISNULL(loc.LocationName, N'') AS LocationName
                FROM LoanItems li
                INNER JOIN BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN Books b ON bc.BookId = b.BookId
                LEFT JOIN Locations loc ON bc.LocationId = loc.LocationId
                WHERE li.LoanId = @LoanId
                ORDER BY li.LoanItemId ASC;";

            return await connection.QueryAsync<LoanItemDTO>(sql, new { LoanId = loanId });
        }

        #endregion

        #region 2. Kiểm tra bạn đọc & Tra cứu kho đóng (2 giai đoạn)

        public async Task<MemberLoanValidationDTO?> GetMemberValidationAsync(string memberCode)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT m.MemberId,
                       m.MemberCode,
                       m.FullName,
                       mt.TypeName,
                       m.MemberStatus,
                       m.ExpiredAt,
                       mt.MaxActiveLoans,
                       mt.LoanPeriodDays,
                       (
                           SELECT COUNT(1)
                           FROM LoanItems li
                           INNER JOIN Loans l ON li.LoanId = l.LoanId
                           WHERE l.MemberId = m.MemberId
                             AND l.LoanStatus = 'Active'
                             AND li.ItemStatus = 'Borrowed'
                       ) AS ActiveBorrowedCount,
                       (
                           SELECT COUNT(1)
                           FROM LoanItems li
                           INNER JOIN Loans l ON li.LoanId = l.LoanId
                           WHERE l.MemberId = m.MemberId
                             AND l.LoanStatus = 'Active'
                             AND li.ItemStatus = 'Borrowed'
                             AND CAST(li.DueAt AS DATE) < CAST(GETDATE() AS DATE)
                       ) AS OverdueCount
                FROM Members m
                INNER JOIN MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                WHERE m.MemberCode = @MemberCode;";

            return await connection.QueryFirstOrDefaultAsync<MemberLoanValidationDTO>(
                sql, new { MemberCode = memberCode.Trim() });
        }

        public async Task<IEnumerable<MemberSelectDTO>> SearchMembersForLoanAsync(string searchValue = "")
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT TOP 30
                       m.MemberId,
                       m.MemberCode,
                       m.FullName,
                       mt.TypeName AS MemberTypeName,
                       m.MemberStatus,
                       m.ExpiredAt,
                       mt.MaxActiveLoans,
                       mt.LoanPeriodDays,
                       (
                           SELECT COUNT(1)
                           FROM LoanItems li
                           INNER JOIN Loans l ON li.LoanId = l.LoanId
                           WHERE l.MemberId = m.MemberId
                             AND l.LoanStatus = 'Active'
                             AND li.ItemStatus = 'Borrowed'
                       ) AS CurrentBorrowedCount,
                       (
                           SELECT COUNT(1)
                           FROM LoanItems li
                           INNER JOIN Loans l ON li.LoanId = l.LoanId
                           WHERE l.MemberId = m.MemberId
                             AND l.LoanStatus = 'Active'
                             AND li.ItemStatus = 'Borrowed'
                             AND CAST(li.DueAt AS DATE) < CAST(GETDATE() AS DATE)
                       ) AS OverdueCount
                FROM Members m
                INNER JOIN MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                WHERE (@HasSearch = 0 OR m.MemberCode LIKE @SearchValue OR m.FullName LIKE @SearchValue OR m.Phone LIKE @SearchValue)
                ORDER BY m.MemberId DESC;";

            return await connection.QueryAsync<MemberSelectDTO>(sql, new
            {
                HasSearch = !string.IsNullOrWhiteSpace(searchValue),
                SearchValue = $"%{searchValue?.Trim()}%"
            });
        }

        public async Task<IEnumerable<BookAvailabilityDTO>> SearchAvailableBooksAsync(string searchValue = "", bool onlyAvailable = true)
        {
            using var connection = _dbHelper.GetConnection();
            bool hasSearch = !string.IsNullOrWhiteSpace(searchValue);
            string searchPattern = hasSearch ? $"%{searchValue.Trim()}%" : "%%";

            const string booksSql = @"
                SELECT TOP 200
                       b.BookId,
                       b.ISBN,
                       b.Title,
                       COUNT(cp.BookCopyId) AS TotalCopies,
                       SUM(CASE WHEN cp.CopyStatus = 'Available' THEN 1 ELSE 0 END) AS AvailableCopies
                FROM Books b
                INNER JOIN BookCopies cp ON cp.BookId = b.BookId
                WHERE b.IsActive = 1
                  AND (@HasSearch = 0
                       OR b.Title LIKE @SearchValue
                       OR b.Subtitle LIKE @SearchValue
                       OR b.ISBN LIKE @SearchValue
                       OR EXISTS (
                           SELECT 1 FROM BookAuthors ba
                           INNER JOIN Authors a ON ba.AuthorId = a.AuthorId
                           WHERE ba.BookId = b.BookId AND a.AuthorName LIKE @SearchValue
                       ))
                GROUP BY b.BookId, b.ISBN, b.Title
                HAVING (@OnlyAvailable = 0 OR SUM(CASE WHEN cp.CopyStatus = 'Available' THEN 1 ELSE 0 END) > 0)
                ORDER BY
                    CASE WHEN @OnlyAvailable = 0 AND SUM(CASE WHEN cp.CopyStatus = 'Available' THEN 1 ELSE 0 END) = 0 THEN 0 ELSE 1 END ASC,
                    b.Title ASC;";

            var books = (await connection.QueryAsync<BookAvailabilityDTO>(booksSql, new
            {
                OnlyAvailable = onlyAvailable,
                HasSearch = hasSearch,
                SearchValue = searchPattern
            })).ToList();

            if (books.Count == 0)
                return books;

            var bookIds = books.Select(b => b.BookId).ToArray();

            const string detailsSql = @"
                SELECT ba.BookId, a.AuthorName
                FROM BookAuthors ba
                INNER JOIN Authors a ON ba.AuthorId = a.AuthorId
                WHERE ba.BookId IN @BookIds
                ORDER BY ba.BookId, ba.AuthorOrder;

                SELECT cp.BookId,
                       ISNULL(NULLIF(LTRIM(RTRIM(loc.LocationName)), N''), N'Chưa xếp kệ') AS LocationName,
                       ISNULL(NULLIF(LTRIM(RTRIM(cp.CopyCondition)), ''), 'Good') AS CopyCondition
                FROM BookCopies cp
                LEFT JOIN Locations loc ON cp.LocationId = loc.LocationId
                WHERE cp.BookId IN @BookIds AND cp.CopyStatus = 'Available';

                SELECT cp.BookId, MIN(li.DueAt) AS NearestDueAt
                FROM LoanItems li
                INNER JOIN Loans l ON li.LoanId = l.LoanId
                INNER JOIN BookCopies cp ON li.BookCopyId = cp.BookCopyId
                WHERE cp.BookId IN @BookIds
                  AND l.LoanStatus = 'Active'
                  AND li.ItemStatus = 'Borrowed'
                GROUP BY cp.BookId;";

            using var multi = await connection.QueryMultipleAsync(detailsSql, new { BookIds = bookIds });
            var authorRows = (await multi.ReadAsync<(int BookId, string AuthorName)>()).ToList();
            var copyRows = (await multi.ReadAsync<(int BookId, string LocationName, string CopyCondition)>()).ToList();
            var dueRows = (await multi.ReadAsync<(int BookId, DateTime? NearestDueAt)>()).ToDictionary(x => x.BookId, x => x.NearestDueAt);

            var authorsByBook = authorRows
                .GroupBy(x => x.BookId)
                .ToDictionary(g => g.Key, g => string.Join(", ", g.Select(x => x.AuthorName)));

            var copiesByBook = copyRows
                .GroupBy(x => x.BookId)
                .ToDictionary(g => g.Key, g => g.ToList());

            foreach (var b in books)
            {
                if (authorsByBook.TryGetValue(b.BookId, out var authors))
                    b.AuthorNames = authors;

                if (copiesByBook.TryGetValue(b.BookId, out var cps))
                {
                    b.LocationSummary = string.Join(", ", cps
                        .GroupBy(c => c.LocationName)
                        .OrderBy(g => g.Key, StringComparer.CurrentCultureIgnoreCase)
                        .Select(g => $"{g.Key} ({g.Count()})"));

                    b.ConditionSummary = string.Join(", ", cps
                        .GroupBy(c => c.CopyCondition)
                        .Select(g => $"{g.Key}: {g.Count()}"));
                }

                if (dueRows.TryGetValue(b.BookId, out var dueAt))
                    b.NearestDueAt = dueAt;
            }

            return books;
        }

        public async Task<IEnumerable<BookCopyLookupDTO>> ListAvailableCopiesByBookAsync(int bookId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT cp.BookCopyId,
                       cp.BookId,
                       b.Title AS BookTitle,
                       cp.Barcode,
                       cp.LocationId,
                       ISNULL(loc.LocationCode, N'') AS LocationCode,
                       ISNULL(loc.LocationName, N'Chưa xếp kệ') AS LocationName,
                       cp.CopyCondition,
                       cp.CopyStatus,
                       cp.AcquisitionPrice,
                       CAST(CASE WHEN ISNULL(cp.Notes, N'') LIKE N'%[[]REF]%'
                                   OR ISNULL(b.Description, N'') LIKE N'%[[]REF]%'
                                 THEN 1 ELSE 0 END AS BIT) AS IsReferenceOnly,
                       (SELECT COUNT(1) FROM BookCopies cp2 WHERE cp2.BookId = cp.BookId AND cp2.CopyStatus = 'Available') AS AvailableCopiesOfBook
                FROM BookCopies cp
                INNER JOIN Books b ON cp.BookId = b.BookId
                LEFT JOIN Locations loc ON cp.LocationId = loc.LocationId
                WHERE cp.BookId = @BookId
                  AND cp.CopyStatus = 'Available'
                ORDER BY loc.LocationName ASC, cp.Barcode ASC;";

            return await connection.QueryAsync<BookCopyLookupDTO>(sql, new { BookId = bookId });
        }

        public async Task<BookCopyLookupDTO?> GetCopyByBarcodeAsync(string barcode)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT cp.BookCopyId,
                       cp.BookId,
                       b.Title AS BookTitle,
                       cp.Barcode,
                       cp.LocationId,
                       ISNULL(loc.LocationCode, N'') AS LocationCode,
                       ISNULL(loc.LocationName, N'Chưa xếp kệ') AS LocationName,
                       cp.CopyCondition,
                       cp.CopyStatus,
                       cp.AcquisitionPrice,
                       CAST(CASE WHEN ISNULL(cp.Notes, N'') LIKE N'%[[]REF]%'
                                   OR ISNULL(b.Description, N'') LIKE N'%[[]REF]%'
                                 THEN 1 ELSE 0 END AS BIT) AS IsReferenceOnly,
                       (SELECT COUNT(1) FROM BookCopies cp2 WHERE cp2.BookId = cp.BookId AND cp2.CopyStatus = 'Available') AS AvailableCopiesOfBook
                FROM BookCopies cp
                INNER JOIN Books b ON cp.BookId = b.BookId
                LEFT JOIN Locations loc ON cp.LocationId = loc.LocationId
                WHERE cp.Barcode = @Barcode;";

            return await connection.QueryFirstOrDefaultAsync<BookCopyLookupDTO>(
                sql, new { Barcode = barcode.Trim() });
        }

        #endregion

        #region 3. Lưu phiếu mượn chính thức (Transaction)

        public async Task<int> CreateLoanAsync(Loan loan, IEnumerable<LoanItem> items)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string insertLoanSql = @"
                    INSERT INTO Loans (LoanCode, MemberId, EmployeeId, BorrowedAt, LoanStatus, Notes)
                    VALUES (LEFT(CONVERT(VARCHAR(36), NEWID()), 15), @MemberId, @EmployeeId, GETDATE(), 'Active', @Notes);
                    SELECT CAST(SCOPE_IDENTITY() AS INT);";

                int newLoanId = await connection.ExecuteScalarAsync<int>(insertLoanSql, loan, transaction);
                string loanCode = $"PM{DateTime.Now:yyMM}-{newLoanId:D4}";

                await connection.ExecuteAsync(
                    "UPDATE Loans SET LoanCode = @LoanCode WHERE LoanId = @LoanId;",
                    new { LoanCode = loanCode, LoanId = newLoanId },
                    transaction);

                const string checkBorrowedSql = @"
                    SELECT CASE WHEN EXISTS (
                        SELECT 1
                        FROM LoanItems
                        WHERE BookCopyId = @BookCopyId
                          AND ItemStatus = 'Borrowed'
                    ) THEN 1 ELSE 0 END;";

                const string updateCopySql = @"
                    UPDATE BookCopies
                    SET CopyStatus = 'OnLoan'
                    WHERE BookCopyId = @BookCopyId AND CopyStatus = 'Available';";

                const string insertItemSql = @"
                    INSERT INTO LoanItems (LoanId, BookCopyId, DueAt, ItemStatus, Notes)
                    VALUES (@LoanId, @BookCopyId, @DueAt, 'Borrowed', @Notes);";

                foreach (var item in items)
                {
                    bool isAlreadyBorrowed = await connection.ExecuteScalarAsync<bool>(
                        checkBorrowedSql, new { item.BookCopyId }, transaction);

                    if (isAlreadyBorrowed)
                        throw new InvalidOperationException($"Bản sao (ID: {item.BookCopyId}) đang nằm trong một phiếu mượn chưa trả.");

                    int updated = await connection.ExecuteAsync(
                        updateCopySql, new { item.BookCopyId }, transaction);

                    if (updated == 0)
                        throw new InvalidOperationException($"Bản sao (ID: {item.BookCopyId}) không còn ở trạng thái sẵn sàng (Available).");

                    item.LoanId = newLoanId;
                    await connection.ExecuteAsync(insertItemSql, item, transaction);
                }

                await transaction.CommitAsync();
                loan.LoanId = newLoanId;
                loan.LoanCode = loanCode;
                return newLoanId;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        #endregion

        #region 4. Trả sách, Gia hạn & Hủy phiếu

        public async Task<IEnumerable<ActiveBorrowedItemDTO>> ListActiveBorrowedItemsAsync(
            string? barcode = null,
            string? memberCode = null,
            string? searchValue = null,
            string? loanCode = null)
        {
            using var connection = _dbHelper.GetConnection();
            var sql = @"
                SELECT li.LoanItemId,
                       li.LoanId,
                       l.LoanCode,
                       m.MemberId,
                       m.MemberCode,
                       m.FullName AS MemberName,
                       m.MemberStatus,
                       m.ExpiredAt AS MemberExpiredAt,
                       mt.LoanPeriodDays,
                       bc.BookCopyId,
                       bc.Barcode,
                       b.Title AS BookTitle,
                       ISNULL(loc.LocationName, N'Chưa xếp kệ') AS LocationName,
                       l.BorrowedAt,
                       li.DueAt,
                       ISNULL(NULLIF(LTRIM(RTRIM(bc.CopyCondition)), ''), 'Good') AS BorrowCondition,
                       ISNULL(NULLIF(LTRIM(RTRIM(bc.CopyCondition)), ''), 'Good') AS ReturnCondition,
                       bc.AcquisitionPrice
                FROM LoanItems li
                INNER JOIN Loans l ON li.LoanId = l.LoanId
                INNER JOIN Members m ON l.MemberId = m.MemberId
                INNER JOIN MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                INNER JOIN BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN Books b ON bc.BookId = b.BookId
                LEFT JOIN Locations loc ON bc.LocationId = loc.LocationId
                WHERE l.LoanStatus = 'Active'
                  AND li.ItemStatus = 'Borrowed'";

            var parameters = new DynamicParameters();
            if (!string.IsNullOrWhiteSpace(barcode))
            {
                sql += " AND bc.Barcode = @Barcode";
                parameters.Add("Barcode", barcode.Trim());
            }
            if (!string.IsNullOrWhiteSpace(memberCode))
            {
                sql += " AND m.MemberCode = @MemberCode";
                parameters.Add("MemberCode", memberCode.Trim());
            }
            if (!string.IsNullOrWhiteSpace(loanCode))
            {
                sql += " AND l.LoanCode = @LoanCode";
                parameters.Add("LoanCode", loanCode.Trim());
            }
            if (!string.IsNullOrWhiteSpace(searchValue))
            {
                sql += " AND (bc.Barcode LIKE @Search OR b.Title LIKE @Search OR m.MemberCode LIKE @Search OR m.FullName LIKE @Search OR l.LoanCode LIKE @Search)";
                parameters.Add("Search", $"%{searchValue.Trim()}%");
            }

            sql += " ORDER BY li.DueAt ASC, l.LoanId DESC;";
            return await connection.QueryAsync<ActiveBorrowedItemDTO>(sql, parameters);
        }

        public async Task<bool> ReturnItemsAsync(
            int loanId,
            IEnumerable<int> loanItemIds,
            string returnCondition,
            bool isLost,
            string? notes)
        {
            var idList = loanItemIds.ToList();
            if (idList.Count == 0) return false;

            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                string newItemStatus = isLost ? "Lost" : "Returned";
                string newCopyStatus = isLost
                    ? "Lost"
                    : (returnCondition == "Damaged" ? "Withdrawn" : "Available");

                const string updateItemSql = @"
                    UPDATE LoanItems
                    SET ReturnedAt = GETDATE(),
                        ItemStatus = @ItemStatus,
                        ReturnCondition = @ReturnCondition,
                        Notes = ISNULL(@Notes, Notes)
                    WHERE LoanItemId IN @LoanItemIds AND ItemStatus = 'Borrowed';";

                await connection.ExecuteAsync(updateItemSql, new
                {
                    ItemStatus = newItemStatus,
                    ReturnCondition = isLost ? null : returnCondition,
                    Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim(),
                    LoanItemIds = idList
                }, transaction);

                string updateCopySql = isLost
                    ? @"UPDATE BookCopies SET CopyStatus = 'Lost'
                        WHERE BookCopyId IN (SELECT BookCopyId FROM LoanItems WHERE LoanItemId IN @LoanItemIds);"
                    : @"UPDATE BookCopies SET CopyStatus = @CopyStatus, CopyCondition = @ReturnCondition
                        WHERE BookCopyId IN (SELECT BookCopyId FROM LoanItems WHERE LoanItemId IN @LoanItemIds);";

                await connection.ExecuteAsync(updateCopySql, new
                {
                    CopyStatus = newCopyStatus,
                    ReturnCondition = returnCondition,
                    LoanItemIds = idList
                }, transaction);

                // Nếu toàn bộ sách trong phiếu không còn dòng nào 'Borrowed' -> tự động Completed
                const string checkRemainingSql = @"
                    SELECT COUNT(1) FROM LoanItems WHERE LoanId = @LoanId AND ItemStatus = 'Borrowed';";
                int remaining = await connection.ExecuteScalarAsync<int>(
                    checkRemainingSql, new { LoanId = loanId }, transaction);

                if (remaining == 0)
                {
                    await connection.ExecuteAsync(
                        "UPDATE Loans SET LoanStatus = 'Completed' WHERE LoanId = @LoanId AND LoanStatus = 'Active';",
                        new { LoanId = loanId }, transaction);
                }

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        public async Task<bool> ExtendDueDateAsync(IEnumerable<int> loanItemIds, int extraDays)
        {
            var idList = loanItemIds.ToList();
            if (idList.Count == 0) return false;

            using var connection = _dbHelper.GetConnection();
            const string validateSql = @"
                SELECT COUNT(1)
                FROM LoanItems li
                INNER JOIN Loans l ON li.LoanId = l.LoanId
                INNER JOIN Members m ON l.MemberId = m.MemberId
                WHERE li.LoanItemId IN @LoanItemIds
                  AND (
                      li.ItemStatus <> 'Borrowed'
                      OR l.LoanStatus <> 'Active'
                      OR CAST(li.DueAt AS DATE) < CAST(GETDATE() AS DATE)
                      OR m.MemberStatus <> 'Active'
                      OR (m.ExpiredAt IS NOT NULL AND CAST(m.ExpiredAt AS DATE) < CAST(GETDATE() AS DATE))
                  );";

            int invalidCount = await connection.ExecuteScalarAsync<int>(validateSql, new { LoanItemIds = idList });
            if (invalidCount > 0)
            {
                throw new InvalidOperationException("Không thể gia hạn: có sách đã quá hạn trả hoặc thẻ bạn đọc đã hết hạn / bị khóa.");
            }

            const string limitSql = @"
                SELECT DISTINCT m.FullName + N' (' + m.MemberCode + N' - tối đa ' + CAST(mt.LoanPeriodDays AS NVARCHAR(10)) + N' ngày)'
                FROM LoanItems li
                INNER JOIN Loans l ON li.LoanId = l.LoanId
                INNER JOIN Members m ON l.MemberId = m.MemberId
                INNER JOIN MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                WHERE li.LoanItemId IN @LoanItemIds
                  AND @ExtraDays > mt.LoanPeriodDays;";

            var exceededMembers = (await connection.QueryAsync<string>(
                limitSql, new { LoanItemIds = idList, ExtraDays = extraDays })).ToList();

            if (exceededMembers.Count > 0)
            {
                throw new InvalidOperationException(
                    $"Không thể gia hạn {extraDays} ngày vì vượt quá số ngày mượn tối đa của hạng thẻ đối với độc giả: {string.Join(", ", exceededMembers)}.");
            }

            const string updateSql = @"
                UPDATE LoanItems
                SET DueAt = DATEADD(DAY, @ExtraDays, DueAt)
                WHERE LoanItemId IN @LoanItemIds
                  AND ItemStatus = 'Borrowed'
                  AND CAST(DueAt AS DATE) >= CAST(GETDATE() AS DATE);";

            return await connection.ExecuteAsync(updateSql, new { ExtraDays = extraDays, LoanItemIds = idList }) > 0;
        }

        public async Task<bool> CancelLoanAsync(int loanId, string reason)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                string? status = await connection.ExecuteScalarAsync<string?>(
                    "SELECT LoanStatus FROM Loans WHERE LoanId = @LoanId;",
                    new { LoanId = loanId }, transaction);

                if (status == null)
                    throw new KeyNotFoundException("Không tìm thấy phiếu mượn.");
                if (status != "Active")
                    throw new InvalidOperationException($"Chỉ được hủy phiếu ở trạng thái 'Active' (hiện tại: '{status}').");

                int processedCount = await connection.ExecuteScalarAsync<int>(
                    "SELECT COUNT(1) FROM LoanItems WHERE LoanId = @LoanId AND ItemStatus <> 'Borrowed';",
                    new { LoanId = loanId }, transaction);

                if (processedCount > 0)
                    throw new InvalidOperationException("Không thể hủy phiếu vì đã có sách được trả hoặc báo mất.");

                await connection.ExecuteAsync(@"
                    UPDATE BookCopies
                    SET CopyStatus = 'Available'
                    WHERE BookCopyId IN (
                        SELECT BookCopyId FROM LoanItems WHERE LoanId = @LoanId AND ItemStatus = 'Borrowed'
                    );", new { LoanId = loanId }, transaction);

                await connection.ExecuteAsync(@"
                    UPDATE LoanItems
                    SET ItemStatus = 'Returned',
                        ReturnedAt = GETDATE(),
                        Notes = CASE
                                    WHEN Notes IS NULL OR Notes = '' THEN N'[Phiếu đã hủy]'
                                    ELSE Notes + N' | [Phiếu đã hủy]'
                                END
                    WHERE LoanId = @LoanId AND ItemStatus = 'Borrowed';",
                    new { LoanId = loanId }, transaction);

                await connection.ExecuteAsync(@"
                    UPDATE Loans
                    SET LoanStatus = 'Cancelled',
                        Notes = CASE
                                    WHEN Notes IS NULL OR Notes = '' THEN @Reason
                                    ELSE Notes + N' | ' + @Reason
                                END
                    WHERE LoanId = @LoanId;",
                    new { LoanId = loanId, Reason = $"[Đã hủy] {reason.Trim()}" }, transaction);

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        #endregion

        #region 5. Tìm lại sách đã báo mất (trong vòng 21 ngày - hoàn 80%)

        public async Task<LoanItemDTO?> GetLoanItemAsync(int loanItemId)
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT li.*,
                       bc.BookId,
                       bc.Barcode,
                       bc.CopyCondition,
                       bc.AcquisitionPrice,
                       b.Title AS BookTitle,
                       b.ISBN,
                       ISNULL(loc.LocationName, N'') AS LocationName
                FROM LoanItems li
                INNER JOIN BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN Books b ON bc.BookId = b.BookId
                LEFT JOIN Locations loc ON bc.LocationId = loc.LocationId
                WHERE li.LoanItemId = @LoanItemId;";

            return await connection.QueryFirstOrDefaultAsync<LoanItemDTO>(sql, new { LoanItemId = loanItemId });
        }

        public async Task<bool> RecoverLostItemAsync(int loanItemId, string returnCondition, string recoverNote)
        {
            using var connection = _dbHelper.GetConnection();
            await connection.OpenAsync();
            using var transaction = connection.BeginTransaction();

            try
            {
                const string checkSql = @"
                    SELECT li.LoanItemId, li.BookCopyId, li.ItemStatus, li.ReturnedAt
                    FROM LoanItems li
                    WHERE li.LoanItemId = @LoanItemId;";

                var row = await connection.QueryFirstOrDefaultAsync(checkSql, new { LoanItemId = loanItemId }, transaction);
                if (row == null)
                    throw new KeyNotFoundException("Không tìm thấy chi tiết sách mượn.");

                if ((string)row.ItemStatus != "Lost")
                    throw new InvalidOperationException("Chỉ có thể hoàn trả đối với sách đang ở trạng thái 'Lost' (đã báo mất).");

                DateTime? lostAt = row.ReturnedAt as DateTime?;
                if (!lostAt.HasValue || (DateTime.Today - lostAt.Value.Date).Days > 21)
                    throw new InvalidOperationException("Đã quá thời hạn 21 ngày (3 tuần) kể từ lúc báo mất, không thể hoàn tiền.");

                string newCopyStatus = returnCondition == "Damaged" ? "Withdrawn" : "Available";

                await connection.ExecuteAsync(@"
                    UPDATE LoanItems
                    SET ItemStatus = 'Returned',
                        ReturnCondition = @ReturnCondition,
                        ReturnedAt = GETDATE(),
                        Notes = CASE
                                    WHEN Notes IS NULL OR Notes = '' THEN @RecoverNote
                                    ELSE Notes + N' | ' + @RecoverNote
                                END
                    WHERE LoanItemId = @LoanItemId;",
                    new
                    {
                        LoanItemId = loanItemId,
                        ReturnCondition = returnCondition,
                        RecoverNote = recoverNote
                    }, transaction);

                await connection.ExecuteAsync(@"
                    UPDATE BookCopies
                    SET CopyCondition = @ReturnCondition,
                        CopyStatus = @CopyStatus
                    WHERE BookCopyId = @BookCopyId;",
                    new
                    {
                        BookCopyId = (int)row.BookCopyId,
                        ReturnCondition = returnCondition,
                        CopyStatus = newCopyStatus
                    }, transaction);

                await transaction.CommitAsync();
                return true;
            }
            catch
            {
                await transaction.RollbackAsync();
                throw;
            }
        }

        #endregion

        #region 6. Thống kê Dashboard Trang chủ

        public async Task<DashboardDTO> GetDashboardStatsAsync()
        {
            using var connection = _dbHelper.GetConnection();
            const string sql = @"
                SELECT
                    (SELECT COUNT(1) FROM Books WHERE IsActive = 1) AS TotalActiveBooks,
                    (SELECT COUNT(1) FROM BookCopies) AS TotalCopies,
                    (SELECT COUNT(1) FROM BookCopies WHERE CopyStatus = 'Available') AS AvailableCopies,
                    (SELECT COUNT(1) FROM Loans WHERE LoanStatus = 'Active') AS ActiveLoansCount,
                    (SELECT COUNT(1) FROM LoanItems li
                     INNER JOIN Loans l ON li.LoanId = l.LoanId
                     WHERE l.LoanStatus = 'Active' AND li.ItemStatus = 'Borrowed'
                       AND CAST(li.DueAt AS DATE) < CAST(GETDATE() AS DATE)) AS OverdueItemsCount,
                    (SELECT COUNT(1) FROM Members
                     WHERE MemberStatus = 'Active'
                       AND ExpiredAt IS NOT NULL
                       AND CAST(ExpiredAt AS DATE) BETWEEN CAST(GETDATE() AS DATE) AND DATEADD(DAY, 30, CAST(GETDATE() AS DATE))) AS ExpiringMembersCount;

                SELECT TOP 8
                       li.LoanItemId,
                       li.LoanId,
                       l.LoanCode,
                       m.MemberId,
                       m.MemberCode,
                       m.FullName AS MemberName,
                       m.MemberStatus,
                       m.ExpiredAt AS MemberExpiredAt,
                       mt.LoanPeriodDays,
                       bc.BookCopyId,
                       bc.Barcode,
                       b.Title AS BookTitle,
                       ISNULL(loc.LocationName, N'') AS LocationName,
                       l.BorrowedAt,
                       li.DueAt,
                       ISNULL(NULLIF(LTRIM(RTRIM(bc.CopyCondition)), ''), 'Good') AS BorrowCondition,
                       ISNULL(NULLIF(LTRIM(RTRIM(bc.CopyCondition)), ''), 'Good') AS ReturnCondition,
                       bc.AcquisitionPrice
                FROM LoanItems li
                INNER JOIN Loans l ON li.LoanId = l.LoanId
                INNER JOIN Members m ON l.MemberId = m.MemberId
                INNER JOIN MemberTypes mt ON m.MemberTypeId = mt.MemberTypeId
                INNER JOIN BookCopies bc ON li.BookCopyId = bc.BookCopyId
                INNER JOIN Books b ON bc.BookId = b.BookId
                LEFT JOIN Locations loc ON bc.LocationId = loc.LocationId
                WHERE l.LoanStatus = 'Active'
                  AND li.ItemStatus = 'Borrowed'
                  AND CAST(li.DueAt AS DATE) < CAST(GETDATE() AS DATE)
                ORDER BY li.DueAt ASC;";

            using var multi = await connection.QueryMultipleAsync(sql);
            var stats = await multi.ReadFirstOrDefaultAsync<DashboardDTO>() ?? new DashboardDTO();
            stats.TopOverdueItems = (await multi.ReadAsync<ActiveBorrowedItemDTO>()).ToList();
            return stats;
        }

        #endregion
    }
}