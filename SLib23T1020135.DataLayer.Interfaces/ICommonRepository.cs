using System.Collections.Generic;
using System.Threading.Tasks;

namespace SLib23T1020135.DataLayer.Interfaces
{
    /// <summary>
    /// Interface chung định nghĩa các phép xử lý dữ liệu cơ bản cho các danh mục.
    /// Hỗ trợ cả thao tác đơn lẻ và thao tác hàng loạt (IEnumerable).
    /// </summary>
    /// <typeparam name="TEntity">Kiểu dữ liệu của Entity.</typeparam>
    public interface ICommonRepository<TEntity> where TEntity : class
    {
        #region 1. Đọc dữ liệu (Read)

        /// <summary>
        /// Lấy danh sách toàn bộ dữ liệu.
        /// </summary>
        Task<IEnumerable<TEntity>> ListAsync();

        /// <summary>
        /// Lấy một bản ghi dữ liệu dựa vào mã định danh (khóa chính).
        /// </summary>
        Task<TEntity?> GetAsync(int id);

        /// <summary>
        /// Kiểm tra xem một bản ghi có dữ liệu tham chiếu ở các bảng khác hay không.
        /// </summary>
        Task<bool> InUsedAsync(int id);

        #endregion

        #region 2. Ghi dữ liệu đơn lẻ (Single Operations)

        /// <summary>
        /// Thêm mới một bản ghi dữ liệu.
        /// </summary>
        /// <returns>Mã ID tự tăng vừa tạo thành công.</returns>
        Task<int> AddAsync(TEntity entity);

        /// <summary>
        /// Cập nhật thông tin một bản ghi dữ liệu.
        /// </summary>
        Task<bool> UpdateAsync(TEntity entity);

        /// <summary>
        /// Xóa một bản ghi dữ liệu dựa vào mã định danh (khóa chính).
        /// </summary>
        Task<bool> DeleteAsync(int id);

        #endregion

        #region 3. Ghi dữ liệu hàng loạt (Bulk / Range Operations với IEnumerable)

        /// <summary>
        /// Thêm mới một danh sách các bản ghi dữ liệu cùng lúc.
        /// </summary>
        /// <param name="entities">Danh sách các entity cần thêm mới.</param>
        /// <returns>Số lượng bản ghi thêm mới thành công.</returns>
        Task<int> AddAsync(IEnumerable<TEntity> entities);

        /// <summary>
        /// Xóa danh sách các bản ghi dữ liệu dựa vào danh sách mã định danh (ID).
        /// </summary>
        /// <param name="ids">Danh sách các mã định danh cần xóa.</param>
        /// <returns>Số lượng bản ghi đã xóa thành công.</returns>
        Task<int> DeleteAsync(IEnumerable<int> ids);

        #endregion
    }
}