using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    public class MemberTypeService
    {
        private readonly IMemberTypeRepository _memberTypeRepository;

        public MemberTypeService(IMemberTypeRepository memberTypeRepository)
        {
            _memberTypeRepository = memberTypeRepository ?? throw new ArgumentNullException(nameof(memberTypeRepository), "Repository không được để null.");
        }

        public async Task<IEnumerable<MemberType>> ListAsync()
        {
            return await _memberTypeRepository.ListAsync();
        }

        public async Task<MemberType?> GetAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã loại độc giả phải lớn hơn 0.");
            }

            return await _memberTypeRepository.GetAsync(id);
        }

        public async Task<int> AddAsync(MemberType memberType)
        {
            ValidateMemberType(memberType);

            var newId = await _memberTypeRepository.AddAsync(memberType);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới loại độc giả thất bại.");
            }

            return newId;
        }

        public async Task<bool> UpdateAsync(MemberType memberType)
        {
            if (memberType == null)
            {
                throw new ArgumentNullException(nameof(memberType), "Dữ liệu loại độc giả không được để null.");
            }

            if (memberType.MemberTypeId <= 0)
            {
                throw new ArgumentException("Mã loại độc giả không hợp lệ để cập nhật.");
            }

            ValidateMemberType(memberType);

            var existingMemberType = await _memberTypeRepository.GetAsync(memberType.MemberTypeId);
            if (existingMemberType == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy loại độc giả có mã ID = {memberType.MemberTypeId} để cập nhật.");
            }

            var success = await _memberTypeRepository.UpdateAsync(memberType);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật thông tin loại độc giả thất bại.");
            }

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã loại độc giả phải lớn hơn 0.");
            }

            var existingMemberType = await _memberTypeRepository.GetAsync(id);
            if (existingMemberType == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy loại độc giả có mã ID = {id} để xóa.");
            }

            bool inUsed = await _memberTypeRepository.InUsedAsync(id);
            if (inUsed)
            {
                throw new InvalidOperationException($"Không thể xóa loại độc giả '{existingMemberType.TypeName}' vì đang có độc giả thuộc loại này.");
            }

            var success = await _memberTypeRepository.DeleteAsync(id);
            if (!success)
            {
                throw new InvalidOperationException("Xóa loại độc giả thất bại.");
            }

            return true;
        }

        public async Task<int> AddRangeAsync(IEnumerable<MemberType> memberTypes)
        {
            if (memberTypes == null)
            {
                throw new ArgumentNullException(nameof(memberTypes), "Danh sách loại độc giả không được để null.");
            }

            var list = memberTypes.ToList();
            if (!list.Any())
            {
                throw new ArgumentException("Danh sách loại độc giả cần thêm không được rỗng.");
            }

            foreach (var mt in list)
            {
                ValidateMemberType(mt);
            }

            return await _memberTypeRepository.AddAsync(list);
        }

        public async Task<int> DeleteRangeAsync(IEnumerable<int> ids)
        {
            if (ids == null)
            {
                throw new ArgumentNullException(nameof(ids), "Danh sách ID không được để null.");
            }

            var idList = ids.ToList();
            if (!idList.Any())
            {
                throw new ArgumentException("Danh sách ID cần xóa không được rỗng.");
            }

            if (idList.Any(id => id <= 0))
            {
                throw new ArgumentException("Danh sách chứa mã ID loại độc giả không hợp lệ (nhỏ hơn hoặc bằng 0).");
            }

            foreach (var id in idList)
            {
                if (await _memberTypeRepository.InUsedAsync(id))
                {
                    throw new InvalidOperationException($"Không thể xóa danh sách vì loại độc giả có ID = {id} đang có dữ liệu tham chiếu.");
                }
            }

            return await _memberTypeRepository.DeleteAsync(idList);
        }

        #region Private Helper Methods

        private static void ValidateMemberType(MemberType memberType)
        {
            if (memberType == null)
            {
                throw new ArgumentNullException(nameof(memberType), "Dữ liệu loại độc giả không được để null.");
            }

            // Chuẩn hóa chuỗi (Trim)
            if (!string.IsNullOrEmpty(memberType.TypeName))
            {
                memberType.TypeName = memberType.TypeName.Trim();
            }

            if (string.IsNullOrWhiteSpace(memberType.TypeName))
            {
                throw new ArgumentException("Tên loại độc giả không được để trống.");
            }

            if (memberType.TypeName.Length > 100)
            {
                throw new ArgumentException("Tên loại độc giả không được vượt quá 100 ký tự.");
            }
        }

        #endregion
    }
}