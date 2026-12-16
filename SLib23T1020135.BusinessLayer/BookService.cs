using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    public class BookService
    {
        private readonly IBookRepository _bookRepository;

        public BookService(IBookRepository bookRepository)
        {
            _bookRepository = bookRepository ?? throw new ArgumentNullException(nameof(bookRepository));
        }

        #region Book CRUD

        public async Task<(IEnumerable<BookDTO> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            int publisherId = 0,
            int languageId = 0,
            int categoryId = 0,
            bool? isActive = true)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            return await _bookRepository.ListAsync(page, pageSize, searchValue, publisherId, languageId, categoryId, isActive);
        }

        public async Task<BookDTO?> GetAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Mã đầu sách phải lớn hơn 0.", nameof(id));

            return await _bookRepository.GetAsync(id);
        }

        public async Task<int> AddAsync(Book book)
        {
            ValidateBook(book);
            book.IsActive = true;
            book.CreatedAt = DateTime.Now;
            book.UpdatedAt = null;

            var newId = await _bookRepository.AddAsync(book);
            if (newId <= 0)
                throw new InvalidOperationException("Thêm mới đầu sách thất bại.");

            return newId;
        }

        public async Task<bool> UpdateAsync(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));
            if (book.BookId <= 0)
                throw new ArgumentException("Mã đầu sách không hợp lệ.");

            ValidateBook(book);

            var existingBook = await _bookRepository.GetAsync(book.BookId);
            if (existingBook == null)
                throw new KeyNotFoundException($"Không tìm thấy đầu sách có mã ID = {book.BookId}.");

            book.UpdatedAt = DateTime.Now;
            return await _bookRepository.UpdateAsync(book);
        }

        /// <summary>
        /// Xóa mềm đầu sách (cập nhật IsActive = false).
        /// </summary>
        public async Task<bool> SoftDeleteAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Mã đầu sách phải lớn hơn 0.", nameof(id));

            var existingBook = await _bookRepository.GetAsync(id);
            if (existingBook == null)
                throw new KeyNotFoundException($"Không tìm thấy đầu sách có mã ID = {id}.");

            return await _bookRepository.SoftDeleteAsync(id);
        }

        /// <summary>
        /// Khôi phục đầu sách đã xóa mềm (cập nhật IsActive = true).
        /// </summary>
        public async Task<bool> RestoreAsync(int id)
        {
            if (id <= 0)
                throw new ArgumentException("Mã đầu sách phải lớn hơn 0.", nameof(id));

            var existingBook = await _bookRepository.GetAsync(id);
            if (existingBook == null)
                throw new KeyNotFoundException($"Không tìm thấy đầu sách có mã ID = {id}.");

            return await _bookRepository.RestoreAsync(id);
        }

        #endregion

        #region BookAuthors & BookCategories

        public async Task<IEnumerable<BookAuthorDTO>> ListAuthorsAsync(int bookId)
            => await _bookRepository.ListAuthorsAsync(bookId);

        public async Task<bool> SyncAuthorsAsync(int bookId, IEnumerable<int> authorIds)
        {
            if (bookId <= 0)
                throw new ArgumentException("Mã đầu sách không hợp lệ.");

            return await _bookRepository.SyncAuthorsAsync(bookId, authorIds);
        }

        public async Task<bool> SaveAuthorAsync(BookAuthor entity)
        {
            if (entity.BookId <= 0 || entity.AuthorId <= 0)
                throw new ArgumentException("Vui lòng chọn đầy đủ đầu sách và tác giả.");
            if (entity.AuthorOrder <= 0)
                entity.AuthorOrder = 1;
            if (!string.IsNullOrEmpty(entity.Contribution))
                entity.Contribution = entity.Contribution.Trim();

            return await _bookRepository.SaveAuthorAsync(entity);
        }

        public async Task<bool> DeleteAuthorAsync(int bookId, int authorId)
            => await _bookRepository.DeleteAuthorAsync(bookId, authorId);

        public async Task<IEnumerable<BookCategoryDTO>> ListCategoriesAsync(int bookId)
            => await _bookRepository.ListCategoriesAsync(bookId);

        public async Task<bool> AddCategoryAsync(BookCategory entity)
        {
            if (entity.BookId <= 0 || entity.CategoryId <= 0)
                throw new ArgumentException("Vui lòng chọn phân loại sách hợp lệ.");

            return await _bookRepository.AddCategoryAsync(entity);
        }

        public async Task<bool> SyncCategoriesAsync(int bookId, IEnumerable<int> categoryIds)
        {
            if (bookId <= 0)
                throw new ArgumentException("Mã đầu sách không hợp lệ.");

            return await _bookRepository.SyncCategoriesAsync(bookId, categoryIds);
        }

        public async Task<bool> DeleteCategoryAsync(int bookId, int categoryId)
            => await _bookRepository.DeleteCategoryAsync(bookId, categoryId);

        #endregion

        #region BookCopies

        public async Task<IEnumerable<BookCopyDTO>> ListCopiesAsync(int bookId)
            => await _bookRepository.ListCopiesAsync(bookId);

        public async Task<BookCopyDTO?> GetCopyAsync(int bookCopyId)
            => await _bookRepository.GetCopyAsync(bookCopyId);

        public async Task<int> AddCopyAsync(BookCopy copy)
        {
            ValidateBookCopy(copy);

            if (await _bookRepository.ExistsBarcodeAsync(copy.Barcode))
                throw new InvalidOperationException($"Mã vạch '{copy.Barcode}' đã tồn tại trên một bản sao sách khác.");

            return await _bookRepository.AddCopyAsync(copy);
        }

        public async Task<int> AddCopiesBatchAsync(
            int bookId,
            string barcodePrefix,
            int startNumber,
            int quantity,
            int? locationId,
            DateTime? acquisitionDate,
            decimal? acquisitionPrice,
            string copyCondition,
            string? notes)
        {
            if (bookId <= 0)
                throw new ArgumentException("Không xác định được đầu sách.");
            if (string.IsNullOrWhiteSpace(barcodePrefix))
                throw new ArgumentException("Tiền tố mã vạch không được để trống.");
            if (startNumber < 0)
                throw new ArgumentException("Số bắt đầu không được nhỏ hơn 0.");
            if (quantity <= 0 || quantity > 200)
                throw new ArgumentException("Số lượng nhập mỗi lần phải từ 1 đến 200 bản sao.");
            if (acquisitionPrice.HasValue && acquisitionPrice.Value < 0)
                throw new ArgumentException("Giá nhập sách không được nhỏ hơn 0.");

            string cleanPrefix = barcodePrefix.Trim();
            string? cleanNotes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim();
            var copiesToInsert = new List<BookCopy>();

            for (int i = 0; i < quantity; i++)
            {
                string barcode = $"{cleanPrefix}{startNumber + i:D4}";
                if (await _bookRepository.ExistsBarcodeAsync(barcode))
                    throw new InvalidOperationException($"Mã vạch '{barcode}' đã tồn tại trong kho. Vui lòng đổi tiền tố hoặc số bắt đầu khác.");

                copiesToInsert.Add(new BookCopy
                {
                    BookId = bookId,
                    Barcode = barcode,
                    LocationId = locationId,
                    AcquisitionDate = acquisitionDate,
                    AcquisitionPrice = acquisitionPrice,
                    CopyCondition = string.IsNullOrWhiteSpace(copyCondition) ? "Good" : copyCondition,
                    CopyStatus = "Available",
                    Notes = cleanNotes
                });
            }

            return await _bookRepository.AddCopiesBatchAsync(copiesToInsert);
        }

        public async Task<bool> UpdateCopyAsync(BookCopy copy)
        {
            if (copy.BookCopyId <= 0)
                throw new ArgumentException("Mã bản sao không hợp lệ.");

            ValidateBookCopy(copy);

            var existing = await _bookRepository.GetCopyAsync(copy.BookCopyId);
            if (existing == null)
                throw new KeyNotFoundException("Không tìm thấy bản sao sách cần cập nhật.");

            if (existing.CopyStatus == "OnLoan" && copy.CopyStatus != "OnLoan")
                throw new InvalidOperationException($"Bản sao '{existing.Barcode}' đang được độc giả mượn, không thể đổi trạng thái thủ công.");

            if (await _bookRepository.ExistsBarcodeAsync(copy.Barcode, copy.BookCopyId))
                throw new InvalidOperationException($"Mã vạch '{copy.Barcode}' đã thuộc về một bản sao sách khác.");

            return await _bookRepository.UpdateCopyAsync(copy);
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
            var ids = copyIds?.Where(id => id > 0).Distinct().ToList() ?? new List<int>();
            if (ids.Count == 0)
                throw new ArgumentException("Vui lòng chọn ít nhất 1 bản sao để cập nhật.");

            bool hasCondition = !string.IsNullOrWhiteSpace(copyCondition);
            bool hasStatus = !string.IsNullOrWhiteSpace(copyStatus);

            if (!updateLocation && !hasCondition && !hasStatus && !updateNotes)
                throw new ArgumentException("Vui lòng chọn ít nhất 1 thông tin cần thay đổi.");

            if (hasStatus)
            {
                foreach (var id in ids)
                {
                    var existing = await _bookRepository.GetCopyAsync(id);
                    if (existing != null && existing.CopyStatus == "OnLoan" && copyStatus != "OnLoan")
                    {
                        throw new InvalidOperationException($"Bản sao '{existing.Barcode}' đang được độc giả mượn, không thể đổi trạng thái lưu thông.");
                    }
                }
            }

            string? cleanNotes = updateNotes && !string.IsNullOrWhiteSpace(notes) ? notes.Trim() : null;
            return await _bookRepository.UpdateCopiesBatchAsync(
                ids, updateLocation, locationId,
                hasCondition ? copyCondition!.Trim() : null,
                hasStatus ? copyStatus!.Trim() : null,
                updateNotes, cleanNotes);
        }

        public async Task<bool> DeleteCopyAsync(int bookCopyId)
        {
            var existing = await _bookRepository.GetCopyAsync(bookCopyId);
            if (existing == null)
                throw new KeyNotFoundException("Không tìm thấy bản sao sách cần xóa.");

            if (existing.CopyStatus == "OnLoan")
                throw new InvalidOperationException($"Bản sao '{existing.Barcode}' đang được độc giả mượn, không thể xóa.");

            if (await _bookRepository.CopyInUsedAsync(bookCopyId))
                throw new InvalidOperationException($"Không thể xóa bản sao '{existing.Barcode}' vì đã phát sinh lịch sử mượn/trả.");

            return await _bookRepository.DeleteCopyAsync(bookCopyId);
        }

        #endregion

        #region Private Validation

        private static void ValidateBook(Book book)
        {
            if (book == null)
                throw new ArgumentNullException(nameof(book));

            if (!string.IsNullOrEmpty(book.ISBN)) book.ISBN = book.ISBN.Trim();
            if (!string.IsNullOrEmpty(book.Title)) book.Title = book.Title.Trim();
            if (!string.IsNullOrEmpty(book.Subtitle)) book.Subtitle = book.Subtitle.Trim();
            if (!string.IsNullOrEmpty(book.Edition)) book.Edition = book.Edition.Trim();
            if (!string.IsNullOrEmpty(book.Description)) book.Description = book.Description.Trim();

            if (string.IsNullOrWhiteSpace(book.Title))
                throw new ArgumentException("Tên sách (Nhan đề chính) không được để trống.", nameof(book.Title));

            if (book.PublicationYear.HasValue && (book.PublicationYear.Value < 1000 || book.PublicationYear.Value > 9999))
                throw new ArgumentException("Năm xuất bản phải nằm trong khoảng 1000 - 9999.", nameof(book.PublicationYear));

            if (book.PageCount.HasValue && book.PageCount.Value <= 0)
                throw new ArgumentException("Số trang phải lớn hơn 0.", nameof(book.PageCount));
        }

        private static void ValidateBookCopy(BookCopy copy)
        {
            if (copy == null)
                throw new ArgumentNullException(nameof(copy));

            if (!string.IsNullOrEmpty(copy.Barcode)) copy.Barcode = copy.Barcode.Trim();
            if (!string.IsNullOrEmpty(copy.Notes)) copy.Notes = copy.Notes.Trim();

            if (copy.BookId <= 0)
                throw new ArgumentException("Không xác định được đầu sách của bản sao.");
            if (string.IsNullOrWhiteSpace(copy.Barcode))
                throw new ArgumentException("Mã vạch bản sao không được để trống.", nameof(copy.Barcode));
            if (copy.AcquisitionPrice.HasValue && copy.AcquisitionPrice.Value < 0)
                throw new ArgumentException("Giá nhập sách không được nhỏ hơn 0.", nameof(copy.AcquisitionPrice));
        }

        #endregion
    }
}