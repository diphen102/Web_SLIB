using System;

namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Phần đầu (header) của một giao dịch mượn.
    /// </summary>
    public class Loan
    {
        /// <summary>Mã phiếu mượn (khóa chính, tự tăng).</summary>
        public int LoanId { get; set; }

        /// <summary>Số phiếu mượn nghiệp vụ, duy nhất.</summary>
        public string LoanCode { get; set; } = string.Empty;

        /// <summary>Mã bạn đọc mượn (Khóa ngoại).</summary>
        public int MemberId { get; set; }

        /// <summary>Mã nhân viên lập phiếu (Khóa ngoại tham chiếu Employees).</summary>
        public int? EmployeeId { get; set; }

        /// <summary>Thời điểm mượn.</summary>
        public DateTime BorrowedAt { get; set; } = DateTime.Now;

        /// <summary>Trạng thái: Active, Completed, Cancelled.</summary>
        public string LoanStatus { get; set; } = "Active";

        /// <summary>Ghi chú.</summary>
        public string? Notes { get; set; }
    }
}