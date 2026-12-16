using System.Collections.Generic;
using System.Threading.Tasks;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.Interfaces
{
    public interface IBookRepository
    {
        Task<(IEnumerable<BookDTO> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            int publisherId = 0,
            int languageId = 0,
            int categoryId = 0,
            bool? isActive = true);

        Task<BookDTO?> GetAsync(int id);
        Task<int> AddAsync(Book entity);
        Task<bool> UpdateAsync(Book entity);
        Task<bool> SoftDeleteAsync(int id);
        Task<bool> RestoreAsync(int id);

        // Tác giả của sách (BookAuthors)
        Task<IEnumerable<BookAuthorDTO>> ListAuthorsAsync(int bookId);
        Task<bool> SaveAuthorAsync(BookAuthor entity);
        Task<bool> DeleteAuthorAsync(int bookId, int authorId);
        Task<bool> SyncAuthorsAsync(int bookId, IEnumerable<int> authorIds);

        // Phân loại của sách (BookCategories)
        Task<IEnumerable<BookCategoryDTO>> ListCategoriesAsync(int bookId);
        Task<bool> AddCategoryAsync(BookCategory entity);
        Task<bool> DeleteCategoryAsync(int bookId, int categoryId);
        Task<bool> SyncCategoriesAsync(int bookId, IEnumerable<int> categoryIds);

        // Bản sao vật lý (BookCopies)
        Task<IEnumerable<BookCopyDTO>> ListCopiesAsync(int bookId);
        Task<BookCopyDTO?> GetCopyAsync(int bookCopyId);
        Task<bool> ExistsBarcodeAsync(string barcode, int excludeCopyId = 0);
        Task<bool> CopyInUsedAsync(int bookCopyId);
        Task<int> AddCopyAsync(BookCopy entity);
        Task<int> AddCopiesBatchAsync(IEnumerable<BookCopy> entities);
        Task<bool> UpdateCopyAsync(BookCopy entity);
        Task<int> UpdateCopiesBatchAsync(
            IEnumerable<int> copyIds,
            bool updateLocation,
            int? locationId,
            string? copyCondition,
            string? copyStatus,
            bool updateNotes,
            string? notes);
        Task<bool> DeleteCopyAsync(int bookCopyId);
    }
}