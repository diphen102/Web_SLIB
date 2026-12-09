using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến Ngôn ngữ (Language).
    /// </summary>
    public class LanguageService
    {
        private readonly ILanguageRepository _languageRepository;

        public LanguageService(ILanguageRepository languageRepository)
        {
            _languageRepository = languageRepository ?? throw new ArgumentNullException(nameof(languageRepository), "Repository không được để null.");
        }

        public async Task<IEnumerable<Language>> ListAsync()
        {
            return await _languageRepository.ListAsync();
        }

        public async Task<Language?> GetAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã ngôn ngữ phải lớn hơn 0.");
            }

            return await _languageRepository.GetAsync(id);
        }

        public async Task<int> AddAsync(Language language)
        {
            ValidateLanguage(language);

            var newId = await _languageRepository.AddAsync(language);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới ngôn ngữ thất bại.");
            }

            return newId;
        }

        public async Task<bool> UpdateAsync(Language language)
        {
            if (language == null)
            {
                throw new ArgumentNullException(nameof(language), "Dữ liệu ngôn ngữ không được để null.");
            }

            if (language.LanguageId <= 0)
            {
                throw new ArgumentException("Mã ngôn ngữ không hợp lệ để cập nhật.");
            }

            ValidateLanguage(language);

            var existingLanguage = await _languageRepository.GetAsync(language.LanguageId);
            if (existingLanguage == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy ngôn ngữ có mã ID = {language.LanguageId} để cập nhật.");
            }

            var success = await _languageRepository.UpdateAsync(language);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật thông tin ngôn ngữ thất bại.");
            }

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã ngôn ngữ phải lớn hơn 0.");
            }

            var existingLanguage = await _languageRepository.GetAsync(id);
            if (existingLanguage == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy ngôn ngữ có mã ID = {id} để xóa.");
            }

            bool inUsed = await _languageRepository.InUsedAsync(id);
            if (inUsed)
            {
                throw new InvalidOperationException($"Không thể xóa ngôn ngữ '{existingLanguage.LanguageName}' vì đang có sách sử dụng ngôn ngữ này.");
            }

            var success = await _languageRepository.DeleteAsync(id);
            if (!success)
            {
                throw new InvalidOperationException("Xóa ngôn ngữ thất bại.");
            }

            return true;
        }

        public async Task<int> AddRangeAsync(IEnumerable<Language> languages)
        {
            if (languages == null)
            {
                throw new ArgumentNullException(nameof(languages), "Danh sách ngôn ngữ không được để null.");
            }

            var languageList = languages.ToList();
            if (!languageList.Any())
            {
                throw new ArgumentException("Danh sách ngôn ngữ cần thêm không được rỗng.");
            }

            foreach (var lang in languageList)
            {
                ValidateLanguage(lang);
            }

            return await _languageRepository.AddAsync(languageList);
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
                throw new ArgumentException("Danh sách chứa mã ID ngôn ngữ không hợp lệ (nhỏ hơn hoặc bằng 0).");
            }

            foreach (var id in idList)
            {
                if (await _languageRepository.InUsedAsync(id))
                {
                    throw new InvalidOperationException($"Không thể xóa danh sách vì ngôn ngữ có ID = {id} đang có dữ liệu tham chiếu.");
                }
            }

            return await _languageRepository.DeleteAsync(idList);
        }

        #region Private Helper Methods

        private static void ValidateLanguage(Language language)
        {
            if (language == null)
            {
                throw new ArgumentNullException(nameof(language), "Dữ liệu ngôn ngữ không được để null.");
            }

            // Chuẩn hóa chuỗi
            if (!string.IsNullOrEmpty(language.LanguageName))
            {
                language.LanguageName = language.LanguageName.Trim();
            }

            // Validation (Không truyền paramName để tránh hiện đuôi Parameter trên UI)
            if (string.IsNullOrWhiteSpace(language.LanguageName))
            {
                throw new ArgumentException("Tên ngôn ngữ không được để trống.");
            }

            if (language.LanguageName.Length > 100)
            {
                throw new ArgumentException("Tên ngôn ngữ không được vượt quá 100 ký tự.");
            }
        }

        #endregion
    }
}