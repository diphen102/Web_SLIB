using System.Collections.Generic;
using System.Threading.Tasks;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.Interfaces
{
    public interface IEmployeeRepository
    {
        Task<(IEnumerable<Employee> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            bool? isWorking = null);

        Task<Employee?> GetAsync(int id);
        Task<bool> InUsedAsync(int id);
        Task<bool> ExistsEmailAsync(string email, int excludeEmployeeId = 0);
        Task<int> AddAsync(Employee entity);
        Task<bool> UpdateAsync(Employee entity);
        Task<bool> UpdateStatusAsync(int employeeId, bool isWorking);
        Task<bool> ResetPasswordAsync(int employeeId, string newPassword);
        Task<bool> DeleteAsync(int id);
        Task<Employee?> AuthorizeAsync(string email, string password);
    }
}