namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Danh mục loại bạn đọc và chính sách mượn tương ứng.
    /// </summary>
    public class MemberType
    {
        /// <summary>Mã loại bạn đọc (khóa chính, tự tăng).</summary>
        public int MemberTypeId { get; set; }

        /// <summary>Tên loại bạn đọc (ví dụ: Sinh viên, Giảng viên).</summary>
        public string TypeName { get; set; } = string.Empty;

        /// <summary>Số bản sao được mượn đồng thời tối đa (>= 0).</summary>
        public int MaxActiveLoans { get; set; } = 3;

        /// <summary>Số ngày mượn mặc định (> 0).</summary>
        public int LoanPeriodDays { get; set; } = 14;

        /// <summary>Số lần gia hạn tối đa (>= 0).</summary>
        public int MaxRenewals { get; set; } = 0;

        /// <summary>Trạng thái sử dụng (1: đang dùng, 0: ngừng dùng).</summary>
        public bool IsActive { get; set; } = true;
    }
}