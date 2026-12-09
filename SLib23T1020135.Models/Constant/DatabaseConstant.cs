namespace SLib23T1020135.Models.Constants
{
    /// <summary>
    /// Chứa toàn bộ các hằng số đại diện cho các giá trị cố định (chuỗi liệt kê, giá trị mặc định)
    /// của các cột trong cơ sở dữ liệu LibraryManagementDB.
    /// </summary>
    public static class DatabaseConstant
    {
        #region Bảng BookAuthors (Sách – Tác giả)

        /// <summary>
        /// Bảng BookAuthors - Cột AuthorOrder: Thứ tự tác giả mặc định (1).
        /// </summary>
        public const short BOOKAUTHORS_AUTHORORDER_DEFAULT = 1;

        #endregion

        #region Bảng BookCopies (Bản sao sách)

        /// <summary>
        /// Bảng BookCopies - Cột CopyCondition: Tình trạng vật lý Mới (New).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_NEW = "New";

        /// <summary>
        /// Bảng BookCopies - Cột CopyCondition: Tình trạng vật lý Tốt (Good).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_GOOD = "Good";

        /// <summary>
        /// Bảng BookCopies - Cột CopyCondition: Tình trạng vật lý Khá / Trung bình (Fair).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_FAIR = "Fair";

        /// <summary>
        /// Bảng BookCopies - Cột CopyCondition: Tình trạng vật lý Hư hỏng (Damaged).
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_DAMAGED = "Damaged";

        /// <summary>
        /// Bảng BookCopies - Cột CopyCondition: Tình trạng vật lý mặc định ('Good').
        /// </summary>
        public const string BOOKCOPIES_COPYCONDITION_DEFAULT = BOOKCOPIES_COPYCONDITION_GOOD;

        /// <summary>
        /// Bảng BookCopies - Cột CopyStatus: Trạng thái Sẵn sàng cho mượn (Available).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_AVAILABLE = "Available";

        /// <summary>
        /// Bảng BookCopies - Cột CopyStatus: Trạng thái Đang mượn (OnLoan).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_ONLOAN = "OnLoan";

        /// <summary>
        /// Bảng BookCopies - Cột CopyStatus: Trạng thái Đã giữ chỗ (Reserved).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_RESERVED = "Reserved";

        /// <summary>
        /// Bảng BookCopies - Cột CopyStatus: Trạng thái Báo mất (Lost).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_LOST = "Lost";

        /// <summary>
        /// Bảng BookCopies - Cột CopyStatus: Trạng thái Rút khỏi lưu thông / Thanh lý (Withdrawn).
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_WITHDRAWN = "Withdrawn";

        /// <summary>
        /// Bảng BookCopies - Cột CopyStatus: Trạng thái lưu thông mặc định ('Available').
        /// </summary>
        public const string BOOKCOPIES_COPYSTATUS_DEFAULT = BOOKCOPIES_COPYSTATUS_AVAILABLE;

        #endregion

        #region Bảng MemberTypes (Loại bạn đọc)

        /// <summary>
        /// Bảng MemberTypes - Cột MaxActiveLoans: Số lượng sách mượn tối đa mặc định (3).
        /// </summary>
        public const int MEMBERTYPES_MAXACTIVELOANS_DEFAULT = 3;

        /// <summary>
        /// Bảng MemberTypes - Cột LoanPeriodDays: Thời hạn mượn mặc định (14 ngày).
        /// </summary>
        public const int MEMBERTYPES_LOANPERIODDAYS_DEFAULT = 14;

        /// <summary>
        /// Bảng MemberTypes - Cột MaxRenewals: Số lần gia hạn tối đa mặc định (0 lần).
        /// </summary>
        public const int MEMBERTYPES_MAXRENEWALS_DEFAULT = 0;

        #endregion

        #region Bảng Members (Bạn đọc)

        /// <summary>
        /// Bảng Members - Cột Gender: Giới tính Nam (Male).
        /// </summary>
        public const string MEMBERS_GENDER_MALE = "Male";

        /// <summary>
        /// Bảng Members - Cột Gender: Giới tính Nữ (Female).
        /// </summary>
        public const string MEMBERS_GENDER_FEMALE = "Female";

        /// <summary>
        /// Bảng Members - Cột Gender: Giới tính Khác (Other).
        /// </summary>
        public const string MEMBERS_GENDER_OTHER = "Other";

        /// <summary>
        /// Bảng Members - Cột MemberStatus: Trạng thái Đang hoạt động (Active).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Bảng Members - Cột MemberStatus: Trạng thái Bị tạm dừng / Khóa thẻ (Suspended).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_SUSPENDED = "Suspended";

        /// <summary>
        /// Bảng Members - Cột MemberStatus: Trạng thái Hết hạn (Expired).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_EXPIRED = "Expired";

        /// <summary>
        /// Bảng Members - Cột MemberStatus: Trạng thái Đã đóng thẻ (Closed).
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_CLOSED = "Closed";

        /// <summary>
        /// Bảng Members - Cột MemberStatus: Trạng thái mặc định khi tạo thẻ ('Active').
        /// </summary>
        public const string MEMBERS_MEMBERSTATUS_DEFAULT = MEMBERS_MEMBERSTATUS_ACTIVE;

        #endregion

        #region Bảng Loans (Phiếu mượn)

        /// <summary>
        /// Bảng Loans - Cột LoanStatus: Trạng thái Phiếu mượn đang hiệu lực (Active).
        /// </summary>
        public const string LOANS_LOANSTATUS_ACTIVE = "Active";

        /// <summary>
        /// Bảng Loans - Cột LoanStatus: Trạng thái Phiếu mượn đã hoàn thành trả (Completed).
        /// </summary>
        public const string LOANS_LOANSTATUS_COMPLETED = "Completed";

        /// <summary>
        /// Bảng Loans - Cột LoanStatus: Trạng thái Phiếu mượn đã hủy (Cancelled).
        /// </summary>
        public const string LOANS_LOANSTATUS_CANCELLED = "Cancelled";

        /// <summary>
        /// Bảng Loans - Cột LoanStatus: Trạng thái mặc định khi tạo phiếu ('Active').
        /// </summary>
        public const string LOANS_LOANSTATUS_DEFAULT = LOANS_LOANSTATUS_ACTIVE;

        #endregion

        #region Bảng LoanItems (Chi tiết phiếu mượn)

        /// <summary>
        /// Bảng LoanItems - Cột ItemStatus: Trạng thái Đang mượn (Borrowed).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_BORROWED = "Borrowed";

        /// <summary>
        /// Bảng LoanItems - Cột ItemStatus: Trạng thái Đã trả sách (Returned).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_RETURNED = "Returned";

        /// <summary>
        /// Bảng LoanItems - Cột ItemStatus: Trạng thái Báo mất sách (Lost).
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_LOST = "Lost";

        /// <summary>
        /// Bảng LoanItems - Cột ItemStatus: Trạng thái dòng mượn mặc định ('Borrowed').
        /// </summary>
        public const string LOANITEMS_ITEMSTATUS_DEFAULT = LOANITEMS_ITEMSTATUS_BORROWED;

        /// <summary>
        /// Bảng LoanItems - Cột ReturnCondition: Tình trạng sách khi trả Mới (New).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_NEW = "New";

        /// <summary>
        /// Bảng LoanItems - Cột ReturnCondition: Tình trạng sách khi trả Tốt (Good).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_GOOD = "Good";

        /// <summary>
        /// Bảng LoanItems - Cột ReturnCondition: Tình trạng sách khi trả Khá / Trung bình (Fair).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_FAIR = "Fair";

        /// <summary>
        /// Bảng LoanItems - Cột ReturnCondition: Tình trạng sách khi trả Hư hỏng (Damaged).
        /// </summary>
        public const string LOANITEMS_RETURNCONDITION_DAMAGED = "Damaged";

        #endregion
    }
}