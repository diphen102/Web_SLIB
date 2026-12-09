using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    public class CategoryService
    {
        private readonly ICategoryRepository _categoryRepository;

        public CategoryService(ICategoryRepository categoryRepository)
        {
            _categoryRepository = categoryRepository ?? throw new ArgumentNullException(nameof(categoryRepository), "Repository không được để null.");
        }

        public async Task<IEnumerable<Category>> ListAsync()
        {
            return await _categoryRepository.ListAsync();
        }

        public async Task<Category?> GetAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã thể loại phải lớn hơn 0.");
            }

            return await _categoryRepository.GetAsync(id);
        }

        public async Task<int> AddAsync(Category category)
        {
            ValidateCategory(category);

            var newId = await _categoryRepository.AddAsync(category);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới thể loại thất bại.");
            }

            return newId;
        }

        public async Task<bool> UpdateAsync(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Dữ liệu thể loại không được để null.");
            }

            if (category.CategoryId <= 0)
            {
                throw new ArgumentException("Mã thể loại không hợp lệ để cập nhật.");
            }

            ValidateCategory(category);

            var existingCategory = await _categoryRepository.GetAsync(category.CategoryId);
            if (existingCategory == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy thể loại có mã ID = {category.CategoryId} để cập nhật.");
            }

            var success = await _categoryRepository.UpdateAsync(category);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật thông tin thể loại thất bại.");
            }

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã thể loại phải lớn hơn 0.");
            }

            var existingCategory = await _categoryRepository.GetAsync(id);
            if (existingCategory == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy thể loại có mã ID = {id} để xóa.");
            }

            bool inUsed = await _categoryRepository.InUsedAsync(id);
            if (inUsed)
            {
                throw new InvalidOperationException($"Không thể xóa thể loại '{existingCategory.CategoryName}' vì đang có sách thuộc thể loại này.");
            }

            var success = await _categoryRepository.DeleteAsync(id);
            if (!success)
            {
                throw new InvalidOperationException("Xóa thể loại thất bại.");
            }

            return true;
        }

        public async Task<int> AddRangeAsync(IEnumerable<Category> categories)
        {
            if (categories == null)
            {
                throw new ArgumentNullException(nameof(categories), "Danh sách thể loại không được để null.");
            }

            var categoryList = categories.ToList();
            if (!categoryList.Any())
            {
                throw new ArgumentException("Danh sách thể loại cần thêm không được rỗng.");
            }

            foreach (var cat in categoryList)
            {
                ValidateCategory(cat);
            }

            return await _categoryRepository.AddAsync(categoryList);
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
                throw new ArgumentException("Danh sách chứa mã ID thể loại không hợp lệ (nhỏ hơn hoặc bằng 0).");
            }

            foreach (var id in idList)
            {
                if (await _categoryRepository.InUsedAsync(id))
                {
                    throw new InvalidOperationException($"Không thể xóa danh sách vì thể loại có ID = {id} đang có dữ liệu tham chiếu.");
                }
            }

            return await _categoryRepository.DeleteAsync(idList);
        }

        #region Private Helper Methods

        private static void ValidateCategory(Category category)
        {
            if (category == null)
            {
                throw new ArgumentNullException(nameof(category), "Dữ liệu thể loại không được để null.");
            }

            // Chuẩn hóa chuỗi (Trim)
            if (!string.IsNullOrEmpty(category.CategoryName))
            {
                category.CategoryName = category.CategoryName.Trim();
            }

            if (!string.IsNullOrEmpty(category.Description))
            {
                category.Description = category.Description.Trim();
            }

            // Validation (Không truyền nameof() để tránh đuôi Parameter hiển thị lên View)
            if (string.IsNullOrWhiteSpace(category.CategoryName))
            {
                throw new ArgumentException("Tên thể loại không được để trống.");
            }

            if (category.CategoryName.Length > 200)
            {
                throw new ArgumentException("Tên thể loại không được vượt quá 200 ký tự.");
            }
        }

        #endregion
    }
}