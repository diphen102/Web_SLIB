namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Lưu danh mục thể loại theo cấu trúc cây (phân cấp cha – con).
    /// </summary>
    public class Category
    {
        /// <summary>Mã thể loại (khóa chính, tự tăng).</summary>
        public int CategoryId { get; set; }

        /// <summary>Tên thể loại.</summary>
        public string CategoryName { get; set; } = string.Empty;

        /// <summary>Mã thể loại cha (NULL nếu là thể loại gốc).</summary>
        public int? ParentCategoryId { get; set; }

        /// <summary>Mô tả thể loại.</summary>
        public string? Description { get; set; }

        /// <summary>Trạng thái sử dụng (1: đang dùng, 0: ngừng dùng).</summary>
        public bool IsActive { get; set; } = true;
    }
}