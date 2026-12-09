using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    /// <summary>
    /// Lớp xử lý nghiệp vụ liên quan đến Vị trí lưu trữ / Kệ sách (Location).
    /// </summary>
    public class LocationService
    {
        private readonly ILocationRepository _locationRepository;

        public LocationService(ILocationRepository locationRepository)
        {
            _locationRepository = locationRepository ?? throw new ArgumentNullException(nameof(locationRepository), "Repository không được để null.");
        }

        public async Task<IEnumerable<Location>> ListAsync()
        {
            return await _locationRepository.ListAsync();
        }

        public async Task<Location?> GetAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã vị trí phải lớn hơn 0.");
            }

            return await _locationRepository.GetAsync(id);
        }

        public async Task<int> AddAsync(Location location)
        {
            ValidateLocation(location);

            var newId = await _locationRepository.AddAsync(location);
            if (newId <= 0)
            {
                throw new InvalidOperationException("Thêm mới vị trí thất bại.");
            }

            return newId;
        }

        public async Task<bool> UpdateAsync(Location location)
        {
            if (location == null)
            {
                throw new ArgumentNullException(nameof(location), "Dữ liệu vị trí không được để null.");
            }

            if (location.LocationId <= 0)
            {
                throw new ArgumentException("Mã vị trí không hợp lệ để cập nhật.");
            }

            ValidateLocation(location);

            var existingLocation = await _locationRepository.GetAsync(location.LocationId);
            if (existingLocation == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy vị trí có mã ID = {location.LocationId} để cập nhật.");
            }

            var success = await _locationRepository.UpdateAsync(location);
            if (!success)
            {
                throw new InvalidOperationException("Cập nhật thông tin vị trí thất bại.");
            }

            return true;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            if (id <= 0)
            {
                throw new ArgumentException("Mã vị trí phải lớn hơn 0.");
            }

            var existingLocation = await _locationRepository.GetAsync(id);
            if (existingLocation == null)
            {
                throw new KeyNotFoundException($"Không tìm thấy vị trí có mã ID = {id} để xóa.");
            }

            bool inUsed = await _locationRepository.InUsedAsync(id);
            if (inUsed)
            {
                throw new InvalidOperationException($"Không thể xóa vị trí '{existingLocation.LocationName}' vì đang chứa sách hoặc bản sao sách.");
            }

            var success = await _locationRepository.DeleteAsync(id);
            if (!success)
            {
                throw new InvalidOperationException("Xóa vị trí thất bại.");
            }

            return true;
        }

        public async Task<int> AddRangeAsync(IEnumerable<Location> locations)
        {
            if (locations == null)
            {
                throw new ArgumentNullException(nameof(locations), "Danh sách vị trí không được để null.");
            }

            var locationList = locations.ToList();
            if (!locationList.Any())
            {
                throw new ArgumentException("Danh sách vị trí cần thêm không được rỗng.");
            }

            foreach (var loc in locationList)
            {
                ValidateLocation(loc);
            }

            return await _locationRepository.AddAsync(locationList);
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
                throw new ArgumentException("Danh sách chứa mã ID vị trí không hợp lệ (nhỏ hơn hoặc bằng 0).");
            }

            foreach (var id in idList)
            {
                if (await _locationRepository.InUsedAsync(id))
                {
                    throw new InvalidOperationException($"Không thể xóa danh sách vì vị trí có ID = {id} đang có dữ liệu tham chiếu.");
                }
            }

            return await _locationRepository.DeleteAsync(idList);
        }

        #region Private Helper Methods

        private static void ValidateLocation(Location location)
        {
            if (location == null)
            {
                throw new ArgumentNullException(nameof(location), "Dữ liệu vị trí không được để null.");
            }

            // Chuẩn hóa chuỗi
            if (!string.IsNullOrEmpty(location.LocationName))
            {
                location.LocationName = location.LocationName.Trim();
            }

            if (!string.IsNullOrEmpty(location.Description))
            {
                location.Description = location.Description.Trim();
            }

            // Validation (Không truyền paramName để tránh hiện đuôi Parameter lên UI)
            if (string.IsNullOrWhiteSpace(location.LocationName))
            {
                throw new ArgumentException("Tên vị trí không được để trống.");
            }

            if (location.LocationName.Length > 200)
            {
                throw new ArgumentException("Tên vị trí không được vượt quá 200 ký tự.");
            }
        }

        #endregion
    }
}