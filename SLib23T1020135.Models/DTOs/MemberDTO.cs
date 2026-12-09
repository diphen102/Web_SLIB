using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.Models.DTOs
{
    /// <summary>
    /// DTO biểu diễn thông tin đầy đủ của bạn đọc kèm tên loại bạn đọc.
    /// </summary>
    public class MemberDTO : Member
    {
        /// <summary>Tên loại bạn đọc (lấy từ bảng MemberTypes).</summary>
        public string TypeName { get; set; } = string.Empty;
    }
}