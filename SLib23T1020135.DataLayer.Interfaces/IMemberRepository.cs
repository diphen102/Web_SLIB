using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.DataLayer.Interfaces
{
    public interface IMemberRepository
    {
        Task<(IEnumerable<MemberDTO> Data, int TotalCount)> ListAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            int memberTypeId = 0,
            string memberStatus = "");

        Task<MemberDTO?> GetAsync(int id);
        Task<bool> InUsedAsync(int id);
        Task<bool> ExistsMemberCodeAsync(string memberCode, int excludeMemberId = 0);
        Task<int> AddAsync(Member entity);
        Task<bool> UpdateAsync(Member entity);
        Task<bool> UpdateStatusAsync(int memberId, string status);
        Task<bool> RenewCardAsync(int memberId, DateTime newExpiredAt);
        Task<bool> DeleteAsync(int id);
    }
}