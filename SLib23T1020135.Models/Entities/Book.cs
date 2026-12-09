using System;

namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Lưu thông tin thư mục của đầu sách.
    /// </summary>
    public class Book
    {
        /// <summary>Mã đầu sách (khóa chính, tự tăng).</summary>
        public int BookId { get; set; }

        /// <summary>Mã ISBN.</summary>
        public string? ISBN { get; set; }

        /// <summary>Nhan đề chính.</summary>
        public string Title { get; set; } = string.Empty;

        /// <summary>Nhan đề phụ.</summary>
        public string? Subtitle { get; set; }

        /// <summary>Mã nhà xuất bản (Khóa ngoại).</summary>
        public int? PublisherId { get; set; }

        /// <summary>Mã ngôn ngữ (Khóa ngoại).</summary>
        public int? LanguageId { get; set; }

        /// <summary>Năm xuất bản (1000–9999).</summary>
        public short? PublicationYear { get; set; }

        /// <summary>Lần xuất bản / phiên bản.</summary>
        public string? Edition { get; set; }

        /// <summary>Tóm tắt nội dung.</summary>
        public string? Description { get; set; }

        /// <summary>Số trang (> 0).</summary>
        public int? PageCount { get; set; }

        /// <summary>Đường dẫn ảnh bìa.</summary>
        public string? CoverImagePath { get; set; }

        /// <summary>Trạng thái sử dụng (1: đang dùng, 0: ngừng dùng).</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Thời điểm tạo bản ghi.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;

        /// <summary>Thời điểm cập nhật gần nhất.</summary>
        public DateTime? UpdatedAt { get; set; }
    }
}