using System;

namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Lưu từng cuốn sách vật lý (bản sao) thuộc một đầu sách, định danh bằng mã vạch.
    /// </summary>
    public class BookCopy
    {
        /// <summary>Mã bản sao (khóa chính, tự tăng).</summary>
        public int BookCopyId { get; set; }

        /// <summary>Mã đầu sách (Khóa ngoại).</summary>
        public int BookId { get; set; }

        /// <summary>Mã vạch dán trên sách, duy nhất.</summary>
        public string Barcode { get; set; } = string.Empty;

        /// <summary>Vị trí lưu trữ (Khóa ngoại).</summary>
        public int? LocationId { get; set; }

        /// <summary>Ngày nhập kho.</summary>
        public DateTime? AcquisitionDate { get; set; }

        /// <summary>Giá nhập (>= 0).</summary>
        public decimal? AcquisitionPrice { get; set; }

        /// <summary>Tình trạng vật lý: New, Good, Fair, Damaged.</summary>
        public string CopyCondition { get; set; } = "Good";

        /// <summary>Trạng thái lưu thông: Available, OnLoan, Reserved, Lost, Withdrawn.</summary>
        public string CopyStatus { get; set; } = "Available";

        /// <summary>Ghi chú.</summary>
        public string? Notes { get; set; }
    }
}