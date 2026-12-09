using System;

namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Chi tiết từng bản sao sách thuộc một phiếu mượn.
    /// </summary>
    public class LoanItem
    {
        /// <summary>Mã dòng chi tiết (khóa chính, tự tăng).</summary>
        public int LoanItemId { get; set; }

        /// <summary>Mã phiếu mượn (Khóa ngoại).</summary>
        public int LoanId { get; set; }

        /// <summary>Mã bản sao được mượn (Khóa ngoại).</summary>
        public int BookCopyId { get; set; }

        /// <summary>Hạn trả.</summary>
        public DateTime DueAt { get; set; }

        /// <summary>Thời điểm trả / ghi nhận mất.</summary>
        public DateTime? ReturnedAt { get; set; }

        /// <summary>Trạng thái: Borrowed, Returned, Lost.</summary>
        public string ItemStatus { get; set; } = "Borrowed";

        /// <summary>Tình trạng khi trả: New, Good, Fair, Damaged.</summary>
        public string? ReturnCondition { get; set; }

        /// <summary>Ghi chú.</summary>
        public string? Notes { get; set; }
    }
}