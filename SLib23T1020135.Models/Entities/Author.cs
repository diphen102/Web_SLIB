using System;

namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Lưu thông tin tác giả.
    /// </summary>
    public class Author
    {
        /// <summary>Mã tác giả (khóa chính, tự tăng).</summary>
        public int AuthorId { get; set; }

        /// <summary>Tên tác giả.</summary>
        public string AuthorName { get; set; } = string.Empty;

        /// <summary>Tiểu sử tác giả.</summary>
        public string? Biography { get; set; }

        /// <summary>Ngày sinh.</summary>
        public DateTime? BirthDate { get; set; }

        /// <summary>Ngày mất.</summary>
        public DateTime? DeathDate { get; set; }

        /// <summary>Trạng thái sử dụng (1: đang dùng, 0: ngừng dùng).</summary>
        public bool IsActive { get; set; } = true;
    }
}