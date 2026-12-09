using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến Nhà xuất bản (Publisher).
    /// </summary>
    public class PublisherService
    {
        private readonly IPublisherRepository _publisherRepository;

        /// <summary>
        /// Khởi tạo PublisherService với Dependency Injection cho IPublisherRepository.
        /// </summary>
        public PublisherService(IPublisherRepository publisherRepository)
        {
            _publisherRepository = publisherRepository ?? throw new ArgumentNullException(nameof(publisherRepository), "Repository không được để null.");
        }

        public async Task<IEnumerable<Publisher>> ListAsync()
        {
            return await _publisherRepository.ListAsync();
        }

        public async Task<Publisher?> GetAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã nhà xuất bản phải lớn hơn 0.");
            }

            return await _publisherRepository.GetAsync(id);
        }

        public async Task<int> AddAsync(Publisher publisher)
        {
            ValidatePublisher(publisher);

            var newId = await _publisherRepository.AddAsync(publisher);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới nhà xuất bản thất bại.");
            }

            return newId;
        }

        public async Task<bool> UpdateAsync(Publisher publisher)
        {
            if (publisher == null)
            {
                throw new ArgumentNullException(nameof(publisher), "Dữ liệu nhà xuất bản không được để null.");
            }

            if (publisher.PublisherId <= 0)
            {
                throw new ArgumentException("Mã nhà xuất bản không hợp lệ để cập nhật.");
            }

            ValidatePublisher(publisher);

            var existingPublisher = await _publisherRepository.GetAsync(publisher.PublisherId);
            if (existingPublisher == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhà xuất bản có mã ID = {publisher.PublisherId} để cập nhật.");
            }

            var success = await _publisherRepository.UpdateAsync(publisher);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật thông tin nhà xuất bản thất bại.");
            }

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã nhà xuất bản phải lớn hơn 0.");
            }

            var existingPublisher = await _publisherRepository.GetAsync(id);
            if (existingPublisher == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy nhà xuất bản có mã ID = {id} để xóa.");
            }

            bool inUsed = await _publisherRepository.InUsedAsync(id);
            if (inUsed)
            {
                throw new InvalidOperationException($"Không thể xóa nhà xuất bản '{existingPublisher.PublisherName}' vì đang có dữ liệu sách tham chiếu.");
            }

            var success = await _publisherRepository.DeleteAsync(id);
            if (!success)
            {
                throw new InvalidOperationException("Xóa nhà xuất bản thất bại.");
            }

            return true;
        }

        public async Task<int> AddRangeAsync(IEnumerable<Publisher> publishers)
        {
            if (publishers == null)
            {
                throw new ArgumentNullException(nameof(publishers), "Danh sách nhà xuất bản không được để null.");
            }

            var publisherList = publishers.ToList();
            if (!publisherList.Any())
            {
                throw new ArgumentException("Danh sách nhà xuất bản cần thêm không được rỗng.");
            }

            foreach (var pub in publisherList)
            {
                ValidatePublisher(pub);
            }

            return await _publisherRepository.AddAsync(publisherList);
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
                throw new ArgumentException("Danh sách chứa mã ID nhà xuất bản không hợp lệ (nhỏ hơn hoặc bằng 0).");
            }

            foreach (var id in idList)
            {
                if (await _publisherRepository.InUsedAsync(id))
                {
                    throw new InvalidOperationException($"Không thể xóa danh sách vì nhà xuất bản có ID = {id} đang có dữ liệu tham chiếu.");
                }
            }

            return await _publisherRepository.DeleteAsync(idList);
        }

        #region Private Helper Methods

        private static void ValidatePublisher(Publisher publisher)
        {
            if (publisher == null)
            {
                throw new ArgumentNullException(nameof(publisher), "Dữ liệu nhà xuất bản không được để null.");
            }

            // Chuẩn hóa chuỗi (Trim)
            if (!string.IsNullOrEmpty(publisher.PublisherName))
            {
                publisher.PublisherName = publisher.PublisherName.Trim();
            }

            // Có thể bổ sung trim cho các trường khác nếu entity Publisher của bạn có (ví dụ: Address, Phone, Email)

            // Kiểm tra tính hợp lệ và KHÔNG truyền nameof() để tránh hiện Parameter trên View
            if (string.IsNullOrWhiteSpace(publisher.PublisherName))
            {
                throw new ArgumentException("Tên nhà xuất bản không được để trống.");
            }

            if (publisher.PublisherName.Length > 200)
            {
                throw new ArgumentException("Tên nhà xuất bản không được vượt quá 200 ký tự.");
            }
        }

        #endregion
    }
}