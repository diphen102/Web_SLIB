using System;

namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Lưu thông tin các nhà xuất bản của đầu sách.
    /// </summary>
    public class Publisher
    {
        /// <summary>Mã nhà xuất bản (khóa chính, tự tăng).</summary>
        public int PublisherId { get; set; }

        /// <summary>Tên nhà xuất bản.</summary>
        public string PublisherName { get; set; } = string.Empty;

        /// <summary>Địa chỉ.</summary>
        public string? Address { get; set; }

        /// <summary>Số điện thoại.</summary>
        public string? Phone { get; set; }

        /// <summary>Địa chỉ email.</summary>
        public string? Email { get; set; }

        /// <summary>Địa chỉ website.</summary>
        public string? Website { get; set; }

        /// <summary>Trạng thái sử dụng (1: đang dùng, 0: ngừng dùng).</summary>
        public bool IsActive { get; set; } = true;

        /// <summary>Thời điểm tạo bản ghi.</summary>
        public DateTime CreatedAt { get; set; } = DateTime.Now;
    }
}