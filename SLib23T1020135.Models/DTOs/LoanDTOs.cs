using SLib23T1020135.Models.Entities;
using System;
using System.Collections.Generic;

namespace SLib23T1020135.Models.DTOs
{
    /// <summary>
    /// Kết quả kiểm tra điều kiện mượn sách của bạn đọc.
    /// </summary>
    public class MemberLoanValidationDTO
    {
        public bool IsEligible { get; set; }
        public string ErrorMessage { get; set; } = string.Empty;

        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string TypeName { get; set; } = string.Empty;
        public string MemberStatus { get; set; } = string.Empty;
        public DateTime? ExpiredAt { get; set; }
        public int MaxActiveLoans { get; set; }
        public int LoanPeriodDays { get; set; }
        public int ActiveBorrowedCount { get; set; }
        public int OverdueCount { get; set; }

        public int RemainingQuota => Math.Max(0, MaxActiveLoans - ActiveBorrowedCount);
    }

    /// <summary>
    /// DTO chọn bạn đọc từ danh sách tra cứu nhanh.
    /// </summary>
    public class MemberSelectDTO
    {
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string MemberTypeName { get; set; } = string.Empty;
        public string MemberStatus { get; set; } = string.Empty;
        public DateTime? ExpiredAt { get; set; }
        public int CurrentBorrowedCount { get; set; }
        public int OverdueCount { get; set; }
        public int MaxActiveLoans { get; set; }
        public int LoanPeriodDays { get; set; }

        public bool CanBorrow => MemberStatus == "Active"
                                 && (!ExpiredAt.HasValue || ExpiredAt.Value.Date >= DateTime.Today)
                                 && OverdueCount == 0
                                 && CurrentBorrowedCount < MaxActiveLoans;
    }

    /// <summary>
    /// Thông tin đầu sách khả dụng phục vụ Giai đoạn 1 (Kho đóng).
    /// </summary>
    public class BookAvailabilityDTO
    {
        public int BookId { get; set; }
        public string? ISBN { get; set; }
        public string Title { get; set; } = string.Empty;
        public string AuthorNames { get; set; } = string.Empty;
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public string LocationSummary { get; set; } = string.Empty;
        public string ConditionSummary { get; set; } = string.Empty;
        public DateTime? NearestDueAt { get; set; }
    }

    /// <summary>
    /// Thông tin bản sao vật lý khi tra cứu theo Barcode hoặc chọn từ danh sách Available.
    /// </summary>
    public class BookCopyLookupDTO
    {
        public int BookCopyId { get; set; }
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string Barcode { get; set; } = string.Empty;
        public int? LocationId { get; set; }
        public string LocationCode { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        public string CopyCondition { get; set; } = "Good";
        public string CopyStatus { get; set; } = "Available";
        public decimal? AcquisitionPrice { get; set; }
    }

    /// <summary>
    /// Dữ liệu phiếu tạm (chờ lấy sách từ kho đóng) lưu trong Session.
    /// </summary>
    public class DraftLoanSession
    {
        public Guid DraftId { get; set; } = Guid.NewGuid();
        public DateTime CreatedAt { get; set; } = DateTime.Now;
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public string MemberTypeName { get; set; } = string.Empty;
        public int MaxActiveLoans { get; set; }
        public int LoanPeriodDays { get; set; }
        public int ActiveBorrowedCount { get; set; }
        public string Notes { get; set; } = string.Empty;
        public List<DraftLoanItem> Items { get; set; } = new();
    }

    public class DraftLoanItem
    {
        public Guid RowKey { get; set; } = Guid.NewGuid();
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public string LocationHint { get; set; } = string.Empty;
        public int BookCopyId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        public string CopyCondition { get; set; } = string.Empty;
        public DateTime DueAt { get; set; }
    }

    /// <summary>
    /// Dòng gom nhóm in Phiếu lấy sách (Pick List) sắp xếp theo Vị trí kệ A -> Z.
    /// </summary>
    public class PickListGroupDTO
    {
        public string LocationLabel { get; set; } = string.Empty;
        public int BookId { get; set; }
        public string BookTitle { get; set; } = string.Empty;
        public int Quantity { get; set; }
    }

    /// <summary>
    /// DTO hiển thị danh sách phiếu mượn.
    /// </summary>
    public class LoanDTO : Loan
    {
        public string MemberCode { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public string MemberStatus { get; set; } = "Active";
        public DateTime? MemberExpiredAt { get; set; }
        public bool IsMemberCardInvalid =>
            MemberStatus != "Active"
            || (MemberExpiredAt.HasValue && MemberExpiredAt.Value.Date < DateTime.Today);
        public string MemberPhone { get; set; } = string.Empty;
        public string EmployeeName { get; set; } = string.Empty;
        public int TotalItems { get; set; }
        public int UnreturnedItems { get; set; }
        public int OverdueItems { get; set; }

        public string ProgressDisplay => $"{TotalItems - UnreturnedItems} / {TotalItems} cuốn đã trả";
        public bool IsOverdue => LoanStatus == "Active" && OverdueItems > 0;
    }

    /// <summary>
    /// DTO hiển thị chi tiết từng bản sao trong phiếu mượn.
    /// </summary>
    public class LoanItemDTO : LoanItem
    {
        public int BookId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public string? ISBN { get; set; }
        public string LocationName { get; set; } = string.Empty;
        public string? CopyCondition { get; set; }
        public decimal? AcquisitionPrice { get; set; }

        public bool IsOverdue => ItemStatus == "Borrowed" && DueAt.Date < DateTime.Today;
        public int OverdueDays => IsOverdue ? (DateTime.Today - DueAt.Date).Days : 0;

        /// <summary>Số tiền đã đền nếu báo mất (ưu tiên AcquisitionPrice, mặc định 100.000đ).</summary>
        public decimal LostFineAmount =>
            (AcquisitionPrice.HasValue && AcquisitionPrice.Value > 0) ? AcquisitionPrice.Value : 100000m;

        /// <summary>Được phép hoàn lại 80% nếu tìm lại sách mất trong vòng 21 ngày (3 tuần).</summary>
        public bool CanRecoverLost =>
            ItemStatus == "Lost"
            && ReturnedAt.HasValue
            && (DateTime.Today - ReturnedAt.Value.Date).Days <= 21;

        public decimal RecoverRefundAmount => LostFineAmount * 0.8m;
    }

    /// <summary>
    /// DTO bản sao đang ở trạng thái Borrowed phục vụ Trả sách & Gia hạn (1 query JOIN).
    /// </summary>
    public class ActiveBorrowedItemDTO
    {
        public int LoanItemId { get; set; }
        public int LoanId { get; set; }
        public string LoanCode { get; set; } = string.Empty;
        public int MemberId { get; set; }
        public string MemberCode { get; set; } = string.Empty;
        public string MemberName { get; set; } = string.Empty;
        public string MemberStatus { get; set; } = "Active";
        public DateTime? MemberExpiredAt { get; set; }
        public bool IsMemberCardInvalid =>
            MemberStatus != "Active"
            || (MemberExpiredAt.HasValue && MemberExpiredAt.Value.Date < DateTime.Today);
        public int BookCopyId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string BookTitle { get; set; } = string.Empty;
        public string LocationName { get; set; } = string.Empty;
        public DateTime BorrowedAt { get; set; }
        public DateTime DueAt { get; set; }
        public string BorrowCondition { get; set; } = "Good";
        public string ReturnCondition { get; set; } = "Good";
        public decimal? AcquisitionPrice { get; set; }
        public bool IsLost { get; set; }
        public string? Notes { get; set; }

        public int OverdueDays => DateTime.Today > DueAt.Date
            ? (DateTime.Today - DueAt.Date).Days
            : 0;

        public decimal LostPenalty =>
            (AcquisitionPrice.HasValue && AcquisitionPrice.Value > 0) ? AcquisitionPrice.Value : 100000m;

        public decimal EstimatedFine
        {
            get
            {
                decimal fine = OverdueDays * 5000m;
                if (IsLost)
                {
                    fine += LostPenalty;
                }
                else if (ReturnCondition == "Damaged" && BorrowCondition != "Damaged")
                {
                    fine += 30000m;
                }
                return fine;
            }
        }
    }

    public class ReturnItemInput
    {
        public int LoanItemId { get; set; }
        public int LoanId { get; set; }
        public string ReturnCondition { get; set; } = "Good";
        public bool IsLost { get; set; }
        public string? Notes { get; set; }
    }

    public class ReturnSummaryDTO
    {
        public int ReturnedCount { get; set; }
        public int LostCount { get; set; }
        public decimal TotalFine { get; set; }
    }

    public class DashboardDTO
    {
        public int TotalActiveBooks { get; set; }
        public int TotalCopies { get; set; }
        public int AvailableCopies { get; set; }
        public int ActiveLoansCount { get; set; }
        public int OverdueItemsCount { get; set; }
        public int ExpiringMembersCount { get; set; }
        public List<ActiveBorrowedItemDTO> TopOverdueItems { get; set; } = new();
    }
}