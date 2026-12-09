using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến Nhân viên (Employee).
    /// </summary>
    public class EmployeeService
    {
        private readonly IEmployeeRepository _employeeRepository;

        public EmployeeService(IEmployeeRepository employeeRepository)
        {
            _employeeRepository = employeeRepository ?? throw new ArgumentNullException(nameof(employeeRepository), "Repository không được để null.");
        }

        /// <summary>
        /// Lấy danh sách nhân viên có phân trang và lọc.
        /// </summary>
        public async Task<(IEnumerable<Employee> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            bool? isWorking = null)
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            return await _employeeRepository.ListAsync(page, pageSize, searchValue, isWorking);
        }

        /// <summary>
        /// Lấy thông tin chi tiết một nhân viên theo mã ID.
        /// </summary>
        public async Task<Employee?> GetAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã nhân viên phải lớn hơn 0.", nameof(id));
            }

            return await _employeeRepository.GetAsync(id);
        }

        /// <summary>
        /// Bổ sung nhân viên mới.
        /// </summary>
        public async Task<int> AddAsync(Employee employee)
        {
            ValidateEmployee(employee, isCreate: true);

            if (await _employeeRepository.ExistsEmailAsync(employee.Email))
            {
                throw new InvalidOperationException($"Địa chỉ email '{employee.Email}' đã được sử dụng cho nhân viên khác.");
            }

            var newId = await _employeeRepository.AddAsync(employee);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới nhân viên thất bại.");
            }

            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin hồ sơ nhân viên (không thay đổi mật khẩu và trạng thái làm việc).
        /// </summary>
        public async Task<bool> UpdateAsync(Employee employee)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee), "Dữ liệu nhân viên không được để null.");
            }

            if (employee.EmployeeId <= 0)
            {
                throw new ArgumentException("Mã nhân viên không hợp lệ để cập nhật.", nameof(employee.EmployeeId));
            }

            ValidateEmployee(employee, isCreate: false);

            var existingEmployee = await _employeeRepository.GetAsync(employee.EmployeeId);
            if (existingEmployee == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhân viên có mã ID = {employee.EmployeeId} để cập nhật.");
            }

            if (await _employeeRepository.ExistsEmailAsync(employee.Email, employee.EmployeeId))
            {
                throw new InvalidOperationException($"Địa chỉ email '{employee.Email}' đã thuộc về một nhân viên khác.");
            }

            var success = await _employeeRepository.UpdateAsync(employee);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật thông tin nhân viên thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Chuyển đổi trạng thái làm việc của nhân viên (Đang làm việc <-> Đã nghỉ việc).
        /// </summary>
        public async Task<bool> ToggleWorkingStatusAsync(int employeeId)
        {
            if (employeeId <= 0)
            {
                throw new ArgumentException("Mã nhân viên phải lớn hơn 0.", nameof(employeeId));
            }

            var existingEmployee = await _employeeRepository.GetAsync(employeeId);
            if (existingEmployee == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhân viên có mã ID = {employeeId}.");
            }

            bool newStatus = !existingEmployee.IsWorking;
            var success = await _employeeRepository.UpdateStatusAsync(employeeId, newStatus);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật trạng thái làm việc của nhân viên thất bại.");
            }

            return newStatus;
        }

        /// <summary>
        /// Đặt lại mật khẩu đăng nhập cho nhân viên.
        /// </summary>
        public async Task<bool> ResetPasswordAsync(int employeeId, string newPassword, string confirmPassword)
        {
            if (employeeId <= 0)
            {
                throw new ArgumentException("Mã nhân viên phải lớn hơn 0.", nameof(employeeId));
            }

            if (string.IsNullOrWhiteSpace(newPassword))
            {
                throw new ArgumentException("Mật khẩu mới không được để trống.", nameof(newPassword));
            }

            if (newPassword.Length < 6)
            {
                throw new ArgumentException("Mật khẩu mới phải có ít nhất 6 ký tự.", nameof(newPassword));
            }

            if (newPassword != confirmPassword)
            {
                throw new ArgumentException("Mật khẩu xác nhận không trùng khớp.", nameof(confirmPassword));
            }

            var existingEmployee = await _employeeRepository.GetAsync(employeeId);
            if (existingEmployee == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhân viên có mã ID = {employeeId}.");
            }

            var success = await _employeeRepository.ResetPasswordAsync(employeeId, newPassword);
            if (!success)
            {
                throw new InvalidOperationException("Đặt lại mật khẩu thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Xóa nhân viên theo mã ID.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã nhân viên phải lớn hơn 0.", nameof(id));
            }

            var existingEmployee = await _employeeRepository.GetAsync(id);
            if (existingEmployee == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhân viên có mã ID = {id} để xóa.");
            }

            bool inUsed = await _employeeRepository.InUsedAsync(id);
            if (inUsed)
            {
                throw new InvalidOperationException($"Không thể xóa nhân viên '{existingEmployee.LastName} {existingEmployee.FirstName}' vì đã phát sinh giao dịch mượn/trả sách. Vui lòng chuyển sang trạng thái 'Đã nghỉ việc'.");
            }

            var success = await _employeeRepository.DeleteAsync(id);
            if (!success)
            {
                throw new InvalidOperationException("Xóa nhân viên thất bại.");
            }

            return true;
        }

        public async Task<Employee?> AuthorizeAsync(string email, string password)
        {
            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                return null;

            return await _employeeRepository.AuthorizeAsync(email.Trim(), password);
        }

        #region Private Helper Methods

        private static void ValidateEmployee(Employee employee, bool isCreate)
        {
            if (employee == null)
            {
                throw new ArgumentNullException(nameof(employee), "Dữ liệu nhân viên không được để null.");
            }

            if (!string.IsNullOrEmpty(employee.LastName)) employee.LastName = employee.LastName.Trim();
            if (!string.IsNullOrEmpty(employee.FirstName)) employee.FirstName = employee.FirstName.Trim();
            if (!string.IsNullOrEmpty(employee.Email)) employee.Email = employee.Email.Trim();
            if (!string.IsNullOrEmpty(employee.Phone)) employee.Phone = employee.Phone.Trim();
            if (!string.IsNullOrEmpty(employee.Address)) employee.Address = employee.Address.Trim();

            if (string.IsNullOrWhiteSpace(employee.LastName))
            {
                throw new ArgumentException("Họ và đệm không được để trống.", nameof(employee.LastName));
            }

            if (string.IsNullOrWhiteSpace(employee.FirstName))
            {
                throw new ArgumentException("Tên nhân viên không được để trống.", nameof(employee.FirstName));
            }

            if (string.IsNullOrWhiteSpace(employee.Email))
            {
                throw new ArgumentException("Email đăng nhập không được để trống.", nameof(employee.Email));
            }

            if (isCreate && string.IsNullOrWhiteSpace(employee.Password))
            {
                throw new ArgumentException("Vui lòng nhập mật khẩu khởi tạo cho nhân viên mới.", nameof(employee.Password));
            }

            if (isCreate && employee.Password!.Length < 6)
            {
                throw new ArgumentException("Mật khẩu khởi tạo phải có ít nhất 6 ký tự.", nameof(employee.Password));
            }

            if (employee.DateOfBirth.HasValue && employee.DateOfBirth.Value.Date > DateTime.Today)
            {
                throw new ArgumentException("Ngày sinh không được lớn hơn ngày hiện tại.", nameof(employee.DateOfBirth));
            }
        }

        #endregion
    }
}