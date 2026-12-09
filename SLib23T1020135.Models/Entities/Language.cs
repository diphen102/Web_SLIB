namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Danh mục ngôn ngữ của sách.
    /// </summary>
    public class Language
    {
        /// <summary>Mã ngôn ngữ (khóa chính, tự tăng).</summary>
        public int LanguageId { get; set; }

        /// <summary>Mã ngôn ngữ chuẩn (ví dụ: vi, en).</summary>
        public string LanguageCode { get; set; } = string.Empty;

        /// <summary>Tên ngôn ngữ.</summary>
        public string LanguageName { get; set; } = string.Empty;

        /// <summary>Trạng thái sử dụng (1: đang dùng, 0: ngừng dùng).</summary>
        public bool IsActive { get; set; } = true;
    }
}