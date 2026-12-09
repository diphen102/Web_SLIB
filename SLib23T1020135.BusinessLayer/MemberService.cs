using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến Bạn đọc (Member).
    /// </summary>
    public class MemberService
    {
        private readonly IMemberRepository _memberRepository;

        public MemberService(IMemberRepository memberRepository)
        {
            _memberRepository = memberRepository ?? throw new ArgumentNullException(nameof(memberRepository), "Repository không được để null.");
        }

        /// <summary>
        /// Lấy danh sách bạn đọc có phân trang và lọc.
        /// </summary>
        public async Task<(IEnumerable<MemberDTO> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            int memberTypeId = 0,
            string memberStatus = "")
        {
            if (page <= 0) page = 1;
            if (pageSize <= 0) pageSize = 10;

            return await _memberRepository.ListAsync(page, pageSize, searchValue, memberTypeId, memberStatus);
        }

        /// <summary>
        /// Lấy thông tin chi tiết một bạn đọc (bao gồm TypeName).
        /// </summary>
        public async Task<MemberDTO?> GetAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã bạn đọc phải lớn hơn 0.", nameof(id));
            }

            return await _memberRepository.GetAsync(id);
        }

        /// <summary>
        /// Bổ sung bạn đọc mới.
        /// </summary>
        public async Task<int> AddAsync(Member member)
        {
            ValidateMember(member, isCreate: true);

            if (await _memberRepository.ExistsMemberCodeAsync(member.MemberCode))
            {
                throw new InvalidOperationException($"Mã thẻ bạn đọc '{member.MemberCode}' đã tồn tại trong hệ thống.");
            }

            var newId = await _memberRepository.AddAsync(member);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới bạn đọc thất bại.");
            }

            return newId;
        }

        /// <summary>
        /// Cập nhật thông tin bạn đọc (không thay đổi trạng thái và ngày hết hạn thẻ).
        /// </summary>
        public async Task<bool> UpdateAsync(Member member)
        {
            if (member == null)
            {
                throw new ArgumentNullException(nameof(member), "Dữ liệu bạn đọc không được để null.");
            }

            if (member.MemberId <= 0)
            {
                throw new ArgumentException("Mã bạn đọc không hợp lệ để cập nhật.", nameof(member.MemberId));
            }

            ValidateMember(member, isCreate: false);

            var existingMember = await _memberRepository.GetAsync(member.MemberId);
            if (existingMember == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy bạn đọc có mã ID = {member.MemberId} để cập nhật.");
            }

            if (await _memberRepository.ExistsMemberCodeAsync(member.MemberCode, member.MemberId))
            {
                throw new InvalidOperationException($"Mã thẻ bạn đọc '{member.MemberCode}' đã được sử dụng bởi bạn đọc khác.");
            }

            var success = await _memberRepository.UpdateAsync(member);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật thông tin bạn đọc thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Khóa hoặc mở khóa tài khoản/thẻ bạn đọc (chuyển đổi giữa Active và Suspended).
        /// </summary>
        public async Task<string> ToggleLockAsync(int memberId)
        {
            if (memberId <= 0)
            {
                throw new ArgumentException("Mã bạn đọc phải lớn hơn 0.", nameof(memberId));
            }

            var existingMember = await _memberRepository.GetAsync(memberId);
            if (existingMember == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy bạn đọc có mã ID = {memberId}.");
            }

            if (existingMember.MemberStatus == "Closed")
            {
                throw new InvalidOperationException("Thẻ bạn đọc đã đóng vĩnh viễn, không thể khóa hoặc mở khóa.");
            }

            if (existingMember.MemberStatus == "Expired")
            {
                throw new InvalidOperationException("Thẻ bạn đọc đã hết hạn. Vui lòng gia hạn thẻ trước khi mở khóa.");
            }

            string newStatus = existingMember.MemberStatus == "Active" ? "Suspended" : "Active";
            var success = await _memberRepository.UpdateStatusAsync(memberId, newStatus);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật trạng thái thẻ bạn đọc thất bại.");
            }

            return newStatus;
        }

        /// <summary>
        /// Gia hạn thẻ bạn đọc.
        /// </summary>
        public async Task<bool> RenewCardAsync(int memberId, DateTime newExpiredAt)
        {
            if (memberId <= 0)
            {
                throw new ArgumentException("Mã bạn đọc phải lớn hơn 0.", nameof(memberId));
            }

            var existingMember = await _memberRepository.GetAsync(memberId);
            if (existingMember == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy bạn đọc có mã ID = {memberId}.");
            }

            if (existingMember.MemberStatus == "Closed")
            {
                throw new InvalidOperationException("Thẻ bạn đọc đã đóng, không thể thực hiện gia hạn.");
            }

            if (newExpiredAt.Date <= DateTime.Today)
            {
                throw new ArgumentException("Ngày hết hạn mới phải lớn hơn ngày hiện tại.", nameof(newExpiredAt));
            }

            if (existingMember.ExpiredAt.HasValue && newExpiredAt.Date <= existingMember.ExpiredAt.Value.Date)
            {
                throw new ArgumentException($"Ngày hết hạn mới phải sau ngày hết hạn hiện tại ({existingMember.ExpiredAt.Value:dd/MM/yyyy}).", nameof(newExpiredAt));
            }

            var success = await _memberRepository.RenewCardAsync(memberId, newExpiredAt.Date);
            if (!success)
            {
                throw new InvalidOperationException("Gia hạn thẻ bạn đọc thất bại.");
            }

            return true;
        }

        /// <summary>
        /// Xóa bạn đọc theo mã ID.
        /// </summary>
        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã bạn đọc phải lớn hơn 0.", nameof(id));
            }

            var existingMember = await _memberRepository.GetAsync(id);
            if (existingMember == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy bạn đọc có mã ID = {id} để xóa.");
            }

            bool inUsed = await _memberRepository.InUsedAsync(id);
            if (inUsed)
            {
                throw new InvalidOperationException($"Không thể xóa bạn đọc '{existingMember.FullName}' vì đang có dữ liệu giao dịch mượn sách tham chiếu.");
            }

            var success = await _memberRepository.DeleteAsync(id);
            if (!success)
            {
                throw new InvalidOperationException("Xóa bạn đọc thất bại.");
            }

            return true;
        }

        #region Private Helper Methods

        private static void ValidateMember(Member member, bool isCreate)
        {
            if (member == null)
            {
                throw new ArgumentNullException(nameof(member), "Dữ liệu bạn đọc không được để null.");
            }

            if (!string.IsNullOrEmpty(member.MemberCode)) member.MemberCode = member.MemberCode.Trim();
            if (!string.IsNullOrEmpty(member.FullName)) member.FullName = member.FullName.Trim();
            if (!string.IsNullOrEmpty(member.Email)) member.Email = member.Email.Trim();
            if (!string.IsNullOrEmpty(member.Phone)) member.Phone = member.Phone.Trim();
            if (!string.IsNullOrEmpty(member.Address)) member.Address = member.Address.Trim();
            if (!string.IsNullOrEmpty(member.Organization)) member.Organization = member.Organization.Trim();
            if (!string.IsNullOrEmpty(member.Notes)) member.Notes = member.Notes.Trim();

            if (string.IsNullOrWhiteSpace(member.MemberCode))
            {
                throw new ArgumentException("Mã thẻ bạn đọc không được để trống.", nameof(member.MemberCode));
            }

            if (member.MemberCode.Length > 50)
            {
                throw new ArgumentException("Mã thẻ bạn đọc không được vượt quá 50 ký tự.", nameof(member.MemberCode));
            }

            if (member.MemberTypeId <= 0)
            {
                throw new ArgumentException("Vui lòng chọn loại bạn đọc hợp lệ.", nameof(member.MemberTypeId));
            }

            if (string.IsNullOrWhiteSpace(member.FullName))
            {
                throw new ArgumentException("Họ và tên bạn đọc không được để trống.", nameof(member.FullName));
            }

            if (member.FullName.Length > 200)
            {
                throw new ArgumentException("Họ và tên bạn đọc không được vượt quá 200 ký tự.", nameof(member.FullName));
            }

            if (isCreate && member.ExpiredAt.HasValue && member.ExpiredAt.Value.Date < member.RegisteredAt.Date)
            {
                throw new ArgumentException("Ngày hết hạn thẻ không thể nhỏ hơn ngày đăng ký thẻ.", nameof(member.ExpiredAt));
            }
        }

        #endregion
    }
}