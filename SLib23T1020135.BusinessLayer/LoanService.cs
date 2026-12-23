using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace SLib23T1020135.BusinessLayer
{
    public class LoanService
    {
        private readonly ILoanRepository _loanRepository;

        public LoanService(ILoanRepository loanRepository)
        {
            _loanRepository = loanRepository ?? throw new ArgumentNullException(nameof(loanRepository));
        }

        #region 1. Danh sách & Chi tiết phiếu mượn

        public Task<(IEnumerable<LoanDTO> Data, int TotalCount)> ListLoansAsync(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            string statusFilter = "All")
        {
            if (page < 1) page = 1;
            if (pageSize < 1) pageSize = 10;
            return _loanRepository.ListLoansAsync(page, pageSize, searchValue?.Trim() ?? "", statusFilter);
        }

        public Task<LoanDTO?> GetLoanAsync(int loanId)
            => _loanRepository.GetLoanAsync(loanId);

        public Task<IEnumerable<LoanItemDTO>> ListLoanItemsAsync(int loanId)
            => _loanRepository.ListLoanItemsAsync(loanId);

        public Task<DashboardDTO> GetDashboardStatsAsync()
            => _loanRepository.GetDashboardStatsAsync();

        #endregion

        #region 2. Kiểm tra bạn đọc & Tra cứu kho đóng

        public async Task<MemberLoanValidationDTO> ValidateMemberForLoanAsync(string memberCode)
        {
            if (string.IsNullOrWhiteSpace(memberCode))
            {
                return new MemberLoanValidationDTO
                {
                    IsEligible = false,
                    ErrorMessage = "Vui lòng nhập hoặc quét mã thẻ bạn đọc."
                };
            }

            var info = await _loanRepository.GetMemberValidationAsync(memberCode);
            if (info == null)
            {
                return new MemberLoanValidationDTO
                {
                    IsEligible = false,
                    ErrorMessage = $"Không tìm thấy bạn đọc có mã thẻ '{memberCode.Trim()}'."
                };
            }

            if (info.MemberStatus != "Active")
            {
                info.IsEligible = false;
                info.ErrorMessage = $"Thẻ bạn đọc '{info.FullName}' đang ở trạng thái '{info.MemberStatus}', không thể mượn sách.";
                return info;
            }

            if (info.ExpiredAt.HasValue && info.ExpiredAt.Value.Date < DateTime.Today)
            {
                info.IsEligible = false;
                info.ErrorMessage = $"Thẻ bạn đọc '{info.FullName}' đã hết hạn từ ngày {info.ExpiredAt:dd/MM/yyyy}.";
                return info;
            }

            if (info.OverdueCount > 0)
            {
                info.IsEligible = false;
                info.ErrorMessage = $"Bạn đọc '{info.FullName}' đang có {info.OverdueCount} cuốn sách quá hạn chưa trả. Vui lòng hoàn trả trước khi mượn mới.";
                return info;
            }

            if (info.ActiveBorrowedCount >= info.MaxActiveLoans)
            {
                info.IsEligible = false;
                info.ErrorMessage = $"Bạn đọc '{info.FullName}' đã mượn đạt giới hạn tối đa ({info.ActiveBorrowedCount}/{info.MaxActiveLoans} cuốn).";
                return info;
            }

            info.IsEligible = true;
            return info;
        }

        public Task<IEnumerable<MemberSelectDTO>> SearchMembersForLoanAsync(string searchValue = "")
            => _loanRepository.SearchMembersForLoanAsync(searchValue);

        public Task<IEnumerable<BookAvailabilityDTO>> SearchAvailableBooksAsync(string searchValue = "", bool onlyAvailable = true)
            => _loanRepository.SearchAvailableBooksAsync(searchValue, onlyAvailable);

        public Task<IEnumerable<BookCopyLookupDTO>> ListAvailableCopiesByBookAsync(int bookId)
            => _loanRepository.ListAvailableCopiesByBookAsync(bookId);

        public async Task<BookCopyLookupDTO?> GetCopyByBarcodeAsync(string barcode)
        {
            if (string.IsNullOrWhiteSpace(barcode)) return null;
            return await _loanRepository.GetCopyByBarcodeAsync(barcode);
        }

        #endregion

        #region 3. Lập phiếu mượn chính thức

        public async Task<int> CreateLoanAsync(string memberCode, int? employeeId, string? notes, List<LoanItem> items)
        {
            if (items == null || items.Count == 0)
                throw new InvalidOperationException("Vui lòng thêm ít nhất một cuốn sách vào phiếu mượn.");

            if (items.Any(x => x.BookCopyId <= 0))
                throw new InvalidOperationException("Còn sách trong giỏ chưa được gán mã vạch (Barcode) thực tế.");

            if (items.Select(x => x.BookCopyId).Distinct().Count() != items.Count)
                throw new InvalidOperationException("Danh sách mượn có bản sao bị trùng lặp.");

            var validation = await ValidateMemberForLoanAsync(memberCode);
            if (!validation.IsEligible)
                throw new InvalidOperationException(validation.ErrorMessage);

            if (items.Count > validation.RemainingQuota)
                throw new InvalidOperationException($"Số sách mượn ({items.Count} cuốn) vượt quá hạn mức còn lại ({validation.RemainingQuota} cuốn) của bạn đọc.");

            var loan = new Loan
            {
                MemberId = validation.MemberId,
                EmployeeId = (employeeId.HasValue && employeeId.Value > 0) ? employeeId.Value : null,
                BorrowedAt = DateTime.Now,
                LoanStatus = "Active",
                Notes = string.IsNullOrWhiteSpace(notes) ? null : notes.Trim()
            };

            return await _loanRepository.CreateLoanAsync(loan, items);
        }

        #endregion

        #region 4. Trả sách, Gia hạn & Hủy phiếu

        public Task<IEnumerable<ActiveBorrowedItemDTO>> ListActiveBorrowedItemsAsync(
            string? barcode = null,
            string? memberCode = null,
            string? searchValue = null,
            string? loanCode = null)
            => _loanRepository.ListActiveBorrowedItemsAsync(barcode, memberCode, searchValue, loanCode);

        public async Task<ReturnSummaryDTO> ReturnItemsAsync(List<ReturnItemInput> inputs)
        {
            if (inputs == null || inputs.Count == 0)
                throw new InvalidOperationException("Vui lòng chọn ít nhất một cuốn sách để trả.");

            var activeMap = (await _loanRepository.ListActiveBorrowedItemsAsync())
                .ToDictionary(x => x.LoanItemId);

            var summary = new ReturnSummaryDTO();

            foreach (var input in inputs)
            {
                if (!activeMap.TryGetValue(input.LoanItemId, out var activeItem))
                    throw new InvalidOperationException($"Sách (LoanItemId={input.LoanItemId}) không còn ở trạng thái đang mượn.");

                string cond = NormalizeCondition(input.ReturnCondition);
                if (!input.IsLost && GetConditionRank(cond) > GetConditionRank(activeItem.BorrowCondition))
                {
                    throw new InvalidOperationException(
                        $"Cuốn '{activeItem.BookTitle}' ({activeItem.Barcode}) lúc mượn ở tình trạng '{activeItem.BorrowCondition}'. Tình trạng lúc trả không thể tốt hơn lúc mượn.");
                }

                activeItem.ReturnCondition = cond;
                activeItem.IsLost = input.IsLost;

                if (input.IsLost) summary.LostCount++;
                else summary.ReturnedCount++;

                decimal fine = activeItem.EstimatedFine;
                summary.TotalFine += fine;

                summary.Items.Add(new ReturnReceiptItemDTO
                {
                    LoanCode = activeItem.LoanCode,
                    MemberCode = activeItem.MemberCode,
                    MemberName = activeItem.MemberName,
                    Barcode = activeItem.Barcode,
                    BookTitle = activeItem.BookTitle,
                    DueAt = activeItem.DueAt,
                    OverdueDays = activeItem.OverdueDays,
                    BorrowCondition = activeItem.BorrowCondition,
                    ReturnCondition = cond,
                    IsLost = input.IsLost,
                    Fine = fine,
                    Notes = string.IsNullOrWhiteSpace(input.Notes) ? null : input.Notes.Trim()
                });
            }

            var groups = inputs.GroupBy(x => new
            {
                x.LoanId,
                ReturnCondition = NormalizeCondition(x.ReturnCondition),
                x.IsLost,
                Notes = string.IsNullOrWhiteSpace(x.Notes) ? null : x.Notes.Trim()
            });

            foreach (var g in groups)
            {
                await _loanRepository.ReturnItemsAsync(
                    g.Key.LoanId,
                    g.Select(x => x.LoanItemId),
                    g.Key.ReturnCondition,
                    g.Key.IsLost,
                    g.Key.Notes);
            }

            return summary;
        }

        public async Task<bool> ExtendDueDateAsync(IEnumerable<int> loanItemIds, int extraDays = 7)
        {
            var ids = loanItemIds?.ToList() ?? new List<int>();
            if (ids.Count == 0)
                throw new InvalidOperationException("Vui lòng chọn ít nhất một cuốn sách để gia hạn.");

            if (extraDays < 1 || extraDays > 60)
                throw new InvalidOperationException("Số ngày gia hạn phải nằm trong khoảng từ 1 đến 60 ngày.");

            return await _loanRepository.ExtendDueDateAsync(ids, extraDays);
        }

        public async Task<bool> CancelLoanAsync(int loanId, string? reason)
        {
            if (loanId <= 0)
                throw new InvalidOperationException("Mã phiếu mượn không hợp lệ.");

            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("Vui lòng nhập lý do hủy phiếu mượn.");

            return await _loanRepository.CancelLoanAsync(loanId, reason);
        }

        #endregion

        #region 5. Tìm lại sách đã báo mất (trong vòng 21 ngày - hoàn 80%)

        public async Task<decimal> RecoverLostItemAsync(int loanItemId, string returnCondition)
        {
            if (loanItemId <= 0)
                throw new InvalidOperationException("Chi tiết sách mượn không hợp lệ.");

            var item = await _loanRepository.GetLoanItemAsync(loanItemId);
            if (item == null)
                throw new KeyNotFoundException("Không tìm thấy chi tiết sách mượn.");

            if (!item.CanRecoverLost)
                throw new InvalidOperationException("Sách này không ở trạng thái 'Lost' hoặc đã quá thời hạn 21 ngày kể từ lúc báo mất.");

            string cond = NormalizeCondition(returnCondition);
            decimal refund = item.RecoverRefundAmount;
            string recoverNote = $"[Tìm lại sách mất - {DateTime.Now:dd/MM/yyyy}] Tình trạng: {cond}, Hoàn 80%: {refund:N0}đ";

            await _loanRepository.RecoverLostItemAsync(loanItemId, cond, recoverNote);
            return refund;
        }

        #endregion

        #region Helpers

        public static int GetConditionRank(string? condition) => condition switch
        {
            "New" => 4,
            "Good" => 3,
            "Fair" => 2,
            "Damaged" => 1,
            _ => 3
        };

        private static string NormalizeCondition(string? condition) => condition switch
        {
            "New" or "Good" or "Fair" or "Damaged" => condition,
            _ => "Good"
        };

        #endregion
    }
}