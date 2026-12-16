using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace SLib23T1020135.DataLayer.Interfaces
{
    public interface ILoanRepository
    {
        // 1. Danh sách & Chi tiết phiếu mượn
        Task<(IEnumerable<LoanDTO> Data, int TotalCount)> ListLoansAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            string statusFilter = "All");

        Task<LoanDTO?> GetLoanAsync(int loanId);
        Task<IEnumerable<LoanItemDTO>> ListLoanItemsAsync(int loanId);

        // 2. Kiểm tra bạn đọc & Tra cứu tạo phiếu (Kho đóng 2 giai đoạn)
        Task<MemberLoanValidationDTO?> GetMemberValidationAsync(string memberCode);
        Task<IEnumerable<MemberSelectDTO>> SearchMembersForLoanAsync(string searchValue = "");
        Task<IEnumerable<BookAvailabilityDTO>> SearchAvailableBooksAsync(string searchValue = "", bool onlyAvailable = true);
        Task<IEnumerable<BookCopyLookupDTO>> ListAvailableCopiesByBookAsync(int bookId);
        Task<BookCopyLookupDTO?> GetCopyByBarcodeAsync(string barcode);

        // 3. Lưu phiếu mượn chính thức (Transaction)
        Task<int> CreateLoanAsync(Loan loan, IEnumerable<LoanItem> items);

        // 4. Trả sách & Gia hạn & Hủy phiếu
        Task<IEnumerable<ActiveBorrowedItemDTO>> ListActiveBorrowedItemsAsync(
            string? barcode = null,
            string? memberCode = null,
            string? searchValue = null,
            string? loanCode = null);

        Task<bool> ReturnItemsAsync(int loanId, IEnumerable<int> loanItemIds, string returnCondition, bool isLost, string? notes);
        Task<bool> ExtendDueDateAsync(IEnumerable<int> loanItemIds, int extraDays);
        Task<bool> CancelLoanAsync(int loanId, string reason);

        // 5. Tìm lại sách đã báo mất (trong vòng 21 ngày - hoàn 80% tiền phạt)
        Task<LoanItemDTO?> GetLoanItemAsync(int loanItemId);
        Task<bool> RecoverLostItemAsync(int loanItemId, string returnCondition, string recoverNote);

        // 6. Thống kê Dashboard Trang chủ
        Task<DashboardDTO> GetDashboardStatsAsync();
    }
}