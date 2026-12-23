using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;
using SLib23T1020135.WebApp.AppCodes;
using System.Text.Json;

namespace SLib23T1020135.WebApp.Controllers;

[Authorize]
public class BorrowingController(LoanService _loanService) : Controller
{
    private const string SessionDraftsKey = "SLIB_DRAFT_LOANS";
    private const string SessionPickListKey = "SLIB_PICKLIST_PREVIEW";

    #region 1. Danh sách Phiếu mượn & Phiếu tạm (Session)

    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 10,
        string searchValue = "",
        string statusFilter = "All")
    {
        var (data, totalCount) = await _loanService.ListLoansAsync(page, pageSize, searchValue, statusFilter);
        int pageCount = (int)Math.Ceiling((double)totalCount / pageSize);
        if (pageCount == 0) pageCount = 1;

        ViewBag.Title = "Quản lý mượn sách";
        ViewBag.Page = page;
        ViewBag.PageSize = pageSize;
        ViewBag.TotalCount = totalCount;
        ViewBag.PageCount = pageCount;
        ViewBag.SearchValue = searchValue;
        ViewBag.StatusFilter = statusFilter;
        ViewBag.DraftLoans = GetDraftsFromSession();

        return View(data);
    }

    [HttpPost]
    public IActionResult DeleteDraft(Guid draftId)
    {
        var drafts = GetDraftsFromSession();
        drafts.RemoveAll(d => d.DraftId == draftId);
        SaveDraftsToSession(drafts);
        TempData["SuccessMessage"] = "Đã xóa phiếu tạm khỏi hàng chờ lấy sách.";
        return RedirectToAction("Index");
    }

    #endregion

    #region 2. Lập phiếu mượn (Mô hình Kho đóng 2 giai đoạn)

    [HttpGet]
    public async Task<IActionResult> Create(Guid? draftId)
    {
        ViewBag.Title = "Lập phiếu mượn sách";
        var draft = new DraftLoanSession();
        var warnings = new List<string>();

        if (draftId.HasValue)
        {
            var found = GetDraftsFromSession().FirstOrDefault(x => x.DraftId == draftId.Value);
            if (found != null)
            {
                draft = found;
                var validItems = new List<DraftLoanItem>();
                foreach (var item in draft.Items)
                {
                    if (string.IsNullOrWhiteSpace(item.Barcode))
                    {
                        validItems.Add(item);
                        continue;
                    }

                    var freshCopy = await _loanService.GetCopyByBarcodeAsync(item.Barcode);
                    if (freshCopy != null && freshCopy.CopyStatus == "Available")
                    {
                        validItems.Add(item);
                    }
                    else
                    {
                        warnings.Add($"Cuốn '{item.BookTitle}' ({item.Barcode}) hiện không còn khả dụng nên đã được loại khỏi giỏ.");
                    }
                }
                draft.Items = validItems;
            }
        }

        ViewBag.InitialDraft = draft;
        ViewBag.DraftWarnings = warnings;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> ValidateMember(string memberCode)
    {
        var result = await _loanService.ValidateMemberForLoanAsync(memberCode);
        return Json(result);
    }

    [HttpGet]
    public async Task<IActionResult> SearchMembers(string searchValue = "")
    {
        var list = await _loanService.SearchMembersForLoanAsync(searchValue);
        return Json(list);
    }

    [HttpGet]
    public async Task<IActionResult> SearchBooks(string searchValue = "", bool onlyAvailable = true)
    {
        var list = await _loanService.SearchAvailableBooksAsync(searchValue, onlyAvailable);
        return Json(list);
    }

    [HttpGet]
    public async Task<IActionResult> AvailableCopies(int bookId)
    {
        var list = await _loanService.ListAvailableCopiesByBookAsync(bookId);
        return Json(list);
    }

    [HttpGet]
    public async Task<IActionResult> LookupBarcode(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Json(new { found = false, message = "Vui lòng nhập hoặc quét mã vạch." });

        var copy = await _loanService.GetCopyByBarcodeAsync(barcode);
        if (copy == null)
            return Json(new { found = false, message = $"Không tìm thấy bản sao có mã vạch '{barcode.Trim()}'." });

        if (copy.CopyStatus != "Available")
            return Json(new { found = false, message = $"Cuốn '{copy.BookTitle}' ({copy.Barcode}) đang ở trạng thái '{copy.CopyStatus}', không thể cho mượn." });

        if (copy.IsReferenceOnly)
            return Json(new { found = false, message = $"Cuốn '{copy.BookTitle}' ({copy.Barcode}) được đánh dấu [REF] (sách quý hiếm / tài liệu tham khảo), chỉ đọc tại chỗ, không cho mượn mang về." });

        return Json(new { found = true, copy });
    }

    [HttpPost]
    public IActionResult SaveDraft([FromBody] DraftLoanSession draft)
    {
        if (draft == null || string.IsNullOrWhiteSpace(draft.MemberCode) || draft.Items.Count == 0)
            return BadRequest(new { success = false, message = "Cần có bạn đọc và ít nhất 1 cuốn sách để lưu phiếu tạm." });

        var drafts = GetDraftsFromSession();
        if (draft.DraftId == Guid.Empty)
            draft.DraftId = Guid.NewGuid();

        draft.CreatedAt = DateTime.Now;
        var existingIdx = drafts.FindIndex(d => d.DraftId == draft.DraftId);
        if (existingIdx >= 0)
            drafts[existingIdx] = draft;
        else
            drafts.Insert(0, draft);

        SaveDraftsToSession(drafts);
        return Json(new { success = true, draftId = draft.DraftId, draftCount = drafts.Count });
    }

    [HttpPost]
    public IActionResult SavePickListPreview([FromBody] DraftLoanSession draft)
    {
        if (draft == null || draft.Items.Count == 0)
            return BadRequest(new { success = false, message = "Giỏ sách đang trống." });

        HttpContext.Session.SetString(SessionPickListKey, JsonSerializer.Serialize(draft));
        return Json(new { success = true, url = Url.Action("PickList", "Borrowing") });
    }

    [HttpGet]
    public IActionResult PickList(Guid? draftId)
    {
        DraftLoanSession? draft = null;
        if (draftId.HasValue)
        {
            draft = GetDraftsFromSession().FirstOrDefault(x => x.DraftId == draftId.Value);
        }
        else
        {
            var raw = HttpContext.Session.GetString(SessionPickListKey);
            if (!string.IsNullOrEmpty(raw))
                draft = JsonSerializer.Deserialize<DraftLoanSession>(raw);
        }

        if (draft == null)
            return RedirectToAction("Index");

        var pickGroups = draft.Items
            .GroupBy(x => new
            {
                LocationLabel = string.IsNullOrWhiteSpace(x.LocationName)
                    ? (string.IsNullOrWhiteSpace(x.LocationHint) ? "Chưa xếp kệ" : x.LocationHint)
                    : x.LocationName,
                x.BookId,
                x.BookTitle
            })
            .Select(g => new PickListGroupDTO
            {
                LocationLabel = g.Key.LocationLabel,
                BookId = g.Key.BookId,
                BookTitle = g.Key.BookTitle,
                Quantity = g.Count()
            })
            .OrderBy(x => x.LocationLabel, StringComparer.CurrentCultureIgnoreCase)
            .ThenBy(x => x.BookTitle, StringComparer.CurrentCultureIgnoreCase)
            .ToList();

        ViewBag.Draft = draft;
        return View(pickGroups);
    }

    [HttpPost]
    public async Task<IActionResult> ConfirmLoan([FromBody] DraftLoanSession draft)
    {
        try
        {
            if (draft == null)
                return BadRequest(new { success = false, message = "Dữ liệu phiếu mượn không hợp lệ." });

            int? employeeId = null;
            if (int.TryParse(User.GetUserData()?.UserId, out int parsedId) && parsedId > 0)
                employeeId = parsedId;

            var loanItems = draft.Items.Select(x => new LoanItem
            {
                BookCopyId = x.BookCopyId,
                DueAt = x.DueAt == default ? DateTime.Today.AddDays(Math.Max(1, draft.LoanPeriodDays)) : x.DueAt
            }).ToList();

            int newLoanId = await _loanService.CreateLoanAsync(draft.MemberCode, employeeId, draft.Notes, loanItems);

            // Xóa khỏi danh sách phiếu tạm nếu được mở từ Session
            if (draft.DraftId != Guid.Empty)
            {
                var drafts = GetDraftsFromSession();
                drafts.RemoveAll(d => d.DraftId == draft.DraftId);
                SaveDraftsToSession(drafts);
            }

            TempData["SuccessMessage"] = $"Lập phiếu mượn thành công ({loanItems.Count} cuốn).";
            return Json(new
            {
                success = true,
                loanId = newLoanId,
                redirectUrl = Url.Action("Details", "Borrowing", new { id = newLoanId })
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - ConfirmLoan]: {ex.Message}");
            return BadRequest(new { success = false, message = ErrorMessageHelper.ToVietnamese(ex) });
        }
    }

    #endregion

    #region 3. Chi tiết phiếu, Gia hạn, Hủy phiếu & Tìm lại sách mất

    [HttpGet]
    public async Task<IActionResult> Details(int id)
    {
        var loan = await _loanService.GetLoanAsync(id);
        if (loan == null)
            return RedirectToAction("Index");

        ViewBag.Title = $"Chi tiết phiếu mượn {loan.LoanCode}";
        ViewBag.Items = await _loanService.ListLoanItemsAsync(id);
        return View(loan);
    }

    [HttpGet]
    public async Task<IActionResult> Print(int id)
    {
        var loan = await _loanService.GetLoanAsync(id);
        if (loan == null)
            return RedirectToAction("Index");

        ViewBag.Items = await _loanService.ListLoanItemsAsync(id);
        return View(loan);
    }

    [HttpPost]
    public async Task<IActionResult> ExtendItem(int loanId, int loanItemId, int extraDays = 7)
    {
        try
        {
            await _loanService.ExtendDueDateAsync(new[] { loanItemId }, extraDays);
            TempData["SuccessMessage"] = $"Đã gia hạn thêm {extraDays} ngày thành công.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - ExtendItem]: {ex.Message}");
            TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
        }
        return RedirectToAction("Details", new { id = loanId });
    }

    [HttpPost]
    public async Task<IActionResult> CancelLoan(int loanId, string reason)
    {
        try
        {
            await _loanService.CancelLoanAsync(loanId, reason);
            TempData["SuccessMessage"] = "Đã hủy phiếu mượn và trả các bản sao về trạng thái sẵn sàng.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - ExtendItem]: {ex.Message}");
            TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
        }
        return RedirectToAction("Details", new { id = loanId });
    }

    [HttpPost]
    public async Task<IActionResult> RecoverLostItem(int loanId, int loanItemId, string returnCondition)
    {
        try
        {
            decimal refund = await _loanService.RecoverLostItemAsync(loanItemId, returnCondition);
            TempData["SuccessMessage"] = $"Đã ghi nhận tìm lại sách mất. Số tiền hoàn lại cho bạn đọc (80%): {refund:N0} VNĐ.";
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - ExtendItem]: {ex.Message}");
            TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
        }
        return RedirectToAction("Details", new { id = loanId });
    }

    #endregion

    #region Session Helpers

    private List<DraftLoanSession> GetDraftsFromSession()
    {
        var raw = HttpContext.Session.GetString(SessionDraftsKey);
        if (string.IsNullOrEmpty(raw))
            return new List<DraftLoanSession>();

        return JsonSerializer.Deserialize<List<DraftLoanSession>>(raw) ?? new List<DraftLoanSession>();
    }

    private void SaveDraftsToSession(List<DraftLoanSession> drafts)
    {
        HttpContext.Session.SetString(SessionDraftsKey, JsonSerializer.Serialize(drafts));
    }

    #endregion
}