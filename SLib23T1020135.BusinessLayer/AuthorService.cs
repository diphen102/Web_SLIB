using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến Tác giả (Author).
    /// </summary>
    public class AuthorService
    {
        private readonly IAuthorRepository _authorRepository;

        /// <summary>
        /// Khởi tạo AuthorService với Dependency Injection cho IAuthorRepository.
        /// </summary>
        /// <param name="authorRepository">Repository thao tác CSDL cho Tác giả.</param>
        /// <exception cref="ArgumentNullException">Ném ra khi authorRepository là null.</exception>
        public AuthorService(IAuthorRepository authorRepository)
        {
            _authorRepository = authorRepository ?? throw new ArgumentNullException(nameof(authorRepository), "Repository không được để null.");
        }

        /// <summary>
        /// Lấy toàn bộ danh sách tác giả.
        /// </summary>
        /// <returns>Danh sách tác giả.</returns>
        public async Task<IEnumerable<Author>> ListAsync()
        {
            return await _authorRepository.ListAsync();
        }

        /// <summary>
        /// Lấy thông tin chi tiết một tác giả theo mã ID.
        /// </summary>
        /// <param name="id">Mã tác giả cần lấy.</param>
        /// <returns>Đối tượng Author.</returns>
        /// <exception cref="ArgumentException">Mã ID không hợp lệ.</exception>
        public async Task<Author?> GetAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã tác giả phải lớn hơn 0.", nameof(id));
            }

            return await _authorRepository.GetAsync(id);
        }

        /// <summary>
        /// Thêm mới một tác giả.
        /// </summary>
        /// <param name="author">Thực thể tác giả cần thêm.</param>
        /// <returns>Mã ID tự tăng của tác giả vừa tạo.</returns>
        /// <exception cref="ArgumentNullException">Đối tượng author truyền vào là null.</exception>
        /// <exception cref="ArgumentException">Dữ liệu tác giả không hợp lệ.</exception>
        /// <exception cref="InvalidOperationException">Lỗi khi thêm tác giả mới vào CSDL.</exception>
        public async Task<int> AddAsync(Author author)
        {
            ValidateAuthor(author);

            var newId = await _authorRepository.AddAsync(author);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới tác giả thất bại.");
            }

            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin tác giả.
        /// </summary>
        /// <param name="author">Thực thể tác giả cần cập nhật.</param>
        /// <returns>True nếu cập nhật thành công.</returns>
        /// <exception cref="ArgumentNullException">Đối tượng author là null.</exception>
        /// <exception cref="ArgumentException">Mã ID hoặc dữ liệu không hợp lệ.</exception>
        /// <exception cref="KeyNotFoundException">Tác giả không tồn tại trong hệ thống.</exception>
        /// <exception cref="InvalidOperationException">Cập nhật dữ liệu thất bại.</exception>
        public async Task<bool> UpdateAsync(Author author)
        {
            if (author == null)
            {
                throw new ArgumentNullException(nameof(author), "Dữ liệu tác giả không được để null.");
            }

            if (author.AuthorId <= 0)
            {
                throw new ArgumentException("Mã tác giả không hợp lệ để cập nhật.", nameof(author.AuthorId));
            }

            ValidateAuthor(author);

            // Kiểm tra tác giả có tồn tại trong CSDL hay không
            var existingAuthor = await _authorRepository.GetAsync(author.AuthorId);
            if (existingAuthor == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy tác giả có mã ID = {author.AuthorId} để cập nhật.");
            }

            var success = await _authorRepository.UpdateAsync(author);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật thông tin tác giả thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Xóa tác giả theo mã ID.
        /// </summary>
        /// <param name="id">Mã tác giả cần xóa.</param>
        /// <returns>True nếu xóa thành công.</returns>
        /// <exception cref="ArgumentException">Mã ID không hợp lệ.</exception>
        /// <exception cref="KeyNotFoundException">Không tìm thấy tác giả.</exception>
        /// <exception cref="InvalidOperationException">Tác giả đang có dữ liệu tham chiếu (sách) hoặc xóa thất bại.</exception>
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã tác giả phải lớn hơn 0.", nameof(id));
            }

            // Kiểm tra sự tồn tại
            var existingAuthor = await _authorRepository.GetAsync(id);
            if (existingAuthor == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy tác giả có mã ID = {id} để xóa.");
            }

            // Ràng buộc nghiệp vụ: Kiểm tra xem tác giả có đang liên kết với sách trong bảng BookAuthors hay không
            bool inUsed = await _authorRepository.InUsedAsync(id);
            if (inUsed)
            {
                throw new InvalidOperationException($"Không thể xóa tác giả '{existingAuthor.AuthorName}' vì đang có dữ liệu sách tham chiếu.");
            }

            var success = await _authorRepository.DeleteAsync(id);
            if (!success)
            {
                throw new InvalidOperationException("Xóa tác giả thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Thêm danh sách tác giả hàng loạt.
        /// </summary>
        /// <param name="authors">Danh sách tác giả cần thêm.</param>
        /// <returns>Số lượng tác giả đã thêm thành công.</returns>
        /// <exception cref="ArgumentNullException">Danh sách tác giả bị null.</exception>
        /// <exception cref="ArgumentException">Danh sách rỗng hoặc có tác giả chứa dữ liệu không hợp lệ.</exception>
        public async Task<int> AddRangeAsync(IEnumerable<Author> authors)
        {
            if (authors == null)
            {
                throw new ArgumentNullException(nameof(authors), "Danh sách tác giả không được để null.");
            }

            var authorList = authors.ToList();
            if (!authorList.Any())
            {
                throw new ArgumentException("Danh sách tác giả cần thêm không được rỗng.", nameof(authors));
            }

            // Kiểm tra tính hợp lệ của từng tác giả trong danh sách
            foreach (var author in authorList)
            {
                ValidateAuthor(author);
            }

            return await _authorRepository.AddAsync(authorList);
        }

        /// <summary>
        /// Xóa danh sách tác giả hàng loạt theo danh sách ID.
        /// </summary>
        /// <param name="ids">Danh sách mã ID tác giả cần xóa.</param>
        /// <returns>Số lượng tác giả đã xóa thành công.</returns>
        /// <exception cref="ArgumentNullException">Danh sách ID bị null.</exception>
        /// <exception cref="ArgumentException">Danh sách ID rỗng hoặc chứa ID không hợp lệ.</exception>
        /// <exception cref="InvalidOperationException">Có tác giả trong danh sách đang được sử dụng ở bảng khác.</exception>
        public async Task<int> DeleteRangeAsync(IEnumerable<int> ids)
        {
            if (ids == null)
            {
                throw new ArgumentNullException(nameof(ids), "Danh sách ID không được để null.");
            }

            var idList = ids.ToList();
            if (!idList.Any())
            {
                throw new ArgumentException("Danh sách ID cần xóa không được rỗng.", nameof(ids));
            }

            if (idList.Any(id => id <= 0))
            {
                throw new ArgumentException("Danh sách chứa mã ID tác giả không hợp lệ (nhỏ hơn hoặc bằng 0).");
            }

            // Kiểm tra từng tác giả xem có đang được tham chiếu hay không
            foreach (var id in idList)
            {
                if (await _authorRepository.InUsedAsync(id))
                {
                    throw new InvalidOperationException($"Không thể xóa danh sách vì tác giả có ID = {id} đang có dữ liệu tham chiếu.");
                }
            }

            return await _authorRepository.DeleteAsync(idList);
        }

        #region Private Helper Methods

        /// <summary>
        /// Hàm riêng kiểm tra các ràng buộc dữ liệu của tác giả và chuẩn hóa chuỗi (Trim).
        /// </summary>
        /// <param name="author">Đối tượng Author cần kiểm tra.</param>
        private static void ValidateAuthor(Author author)
        {
            if (author == null)
            {
                throw new ArgumentNullException(nameof(author), "Dữ liệu tác giả không được để null.");
            }

            // Chuẩn hóa chuỗi (Trim khoảng trắng đầu và cuối)
            if (!string.IsNullOrEmpty(author.AuthorName))
            {
                author.AuthorName = author.AuthorName.Trim();
            }

            if (!string.IsNullOrEmpty(author.Biography))
            {
                author.Biography = author.Biography.Trim();
            }

            // 1. Kiểm tra Tên tác giả (Không được để trống)
            if (string.IsNullOrWhiteSpace(author.AuthorName))
            {
                throw new ArgumentException("Tên tác giả không được để trống.", nameof(author.AuthorName));
            }

            if (author.AuthorName.Length > 200)
            {
                throw new ArgumentException("Tên tác giả không được vượt quá 200 ký tự.", nameof(author.AuthorName));
            }

            // 2. Ràng buộc ngày sinh và ngày mất (DeathDate >= BirthDate)
            if (author.BirthDate.HasValue && author.DeathDate.HasValue)
            {
                if (author.DeathDate.Value < author.BirthDate.Value)
                {
                    throw new ArgumentException("Ngày mất không thể nhỏ hơn ngày sinh.", nameof(author.DeathDate));
                }
            }
        }

        #endregion
    }
}