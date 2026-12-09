namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Bảng liên kết thể hiện quan hệ nhiều – nhiều giữa Books và Categories.
    /// </summary>
    public class BookCategory
    {
        /// <summary>Mã đầu sách (Khóa chính, Khóa ngoại).</summary>
        public int BookId { get; set; }

        /// <summary>Mã thể loại (Khóa chính, Khóa ngoại).</summary>
        public int CategoryId { get; set; }
    }
}