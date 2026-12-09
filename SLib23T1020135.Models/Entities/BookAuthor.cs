namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Bảng liên kết thể hiện quan hệ nhiều – nhiều giữa Books và Authors.
    /// </summary>
    public class BookAuthor
    {
        /// <summary>Mã đầu sách (Khóa chính, Khóa ngoại).</summary>
        public int BookId { get; set; }

        /// <summary>Mã tác giả (Khóa chính, Khóa ngoại).</summary>
        public int AuthorId { get; set; }

        /// <summary>Thứ tự tác giả trong đầu sách (> 0).</summary>
        public short AuthorOrder { get; set; } = 1;

        /// <summary>Vai trò đóng góp (tác giả, chủ biên, dịch giả...).</summary>
        public string? Contribution { get; set; }
    }
}