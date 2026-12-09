namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Danh mục vị trí lưu trữ vật lý của bản sao sách (tầng, phòng, kệ).
    /// </summary>
    public class Location
    {
        /// <summary>Mã vị trí (khóa chính, tự tăng).</summary>
        public int LocationId { get; set; }

        /// <summary>Mã vị trí nghiệp vụ, duy nhất.</summary>
        public string LocationCode { get; set; } = string.Empty;

        /// <summary>Tên vị trí.</summary>
        public string LocationName { get; set; } = string.Empty;

        /// <summary>Tầng.</summary>
        public string? Floor { get; set; }

        /// <summary>Phòng.</summary>
        public string? Room { get; set; }

        /// <summary>Kệ / giá sách.</summary>
        public string? Shelf { get; set; }

        /// <summary>Mô tả chi tiết.</summary>
        public string? Description { get; set; }

        /// <summary>Trạng thái sử dụng (1: đang dùng, 0: ngừng dùng).</summary>
        public bool IsActive { get; set; } = true;
    }
}