using System;

namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Lưu thông tin bạn đọc (thành viên thư viện) và trạng thái thẻ.
    /// </summary>
    public class Member
    {
        /// <summary>Mã bạn đọc (khóa chính, tự tăng).</summary>
        public int MemberId { get; set; }

        /// <summary>Mã thẻ bạn đọc, duy nhất.</summary>
        public string MemberCode { get; set; } = string.Empty;

        /// <summary>Loại bạn đọc (Khóa ngoại).</summary>
        public int MemberTypeId { get; set; }

        /// <summary>Họ và tên.</summary>
        public string FullName { get; set; } = string.Empty;

        /// <summary>Ngày sinh.</summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>Giới tính: Male, Female, Other.</summary>
        public string? Gender { get; set; }

        /// <summary>Địa chỉ email.</summary>
        public string? Email { get; set; }

        /// <summary>Số điện thoại.</summary>
        public string? Phone { get; set; }

        /// <summary>Địa chỉ.</summary>
        public string? Address { get; set; }

        /// <summary>Đơn vị / khoa / lớp.</summary>
        public string? Organization { get; set; }

        /// <summary>Thời điểm đăng ký thẻ.</summary>
        public DateTime RegisteredAt { get; set; } = DateTime.Now;

        /// <summary>Ngày hết hạn thẻ.</summary>
        public DateTime? ExpiredAt { get; set; }

        /// <summary>Trạng thái: Active, Suspended, Expired, Closed.</summary>
        public string MemberStatus { get; set; } = "Active";

        /// <summary>Ghi chú.</summary>
        public string? Notes { get; set; }
    }
}