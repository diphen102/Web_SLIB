using System;

namespace SLib23T1020135.Models.Entities
{
    /// <summary>
    /// Lưu thông tin nhân viên thư viện.
    /// </summary>
    public class Employee
    {
        /// <summary>Mã nhân viên (khóa chính, tự tăng).</summary>
        public int EmployeeId { get; set; }

        /// <summary>Tên nhân viên.</summary>
        public string FirstName { get; set; } = string.Empty;

        /// <summary>Họ và đệm.</summary>
        public string LastName { get; set; } = string.Empty;

        /// <summary>Ngày sinh.</summary>
        public DateTime? DateOfBirth { get; set; }

        /// <summary>Địa chỉ email.</summary>
        public string Email { get; set; } = string.Empty;

        /// <summary>Số điện thoại.</summary>
        public string? Phone { get; set; }

        /// <summary>Địa chỉ liên hệ.</summary>
        public string? Address { get; set; }

        /// <summary>Mật khẩu đăng nhập.</summary>
        public string? Password { get; set; }

        /// <summary>Trạng thái làm việc (1: đang làm việc, 0: đã nghỉ việc).</summary>
        public bool IsWorking { get; set; } = true;
    }
}