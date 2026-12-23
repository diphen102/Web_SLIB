using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.WebApp.AppCodes;
using System.Text.Json;

namespace SLib23T1020135.WebApp.Controllers;

[Authorize]
public class ReturnsController(LoanService _loanService) : Controller
{
    private const string SessionReturnReceiptKey = "SLIB_LAST_RETURN_RECEIPT";
    public IActionResult Index(string? memberCode = null)
    {
        ViewBag.Title = "Quản lý trả sách";
        ViewBag.InitialMemberCode = memberCode ?? string.Empty;
        return View();
    }

    [HttpGet]
    public async Task<IActionResult> LookupByBarcode(string barcode)
    {
        if (string.IsNullOrWhiteSpace(barcode))
            return Json(new { found = false, message = "Vui lòng nhập hoặc quét Barcode." });

        var list = await _loanService.ListActiveBorrowedItemsAsync(barcode: barcode);
        var item = list.FirstOrDefault();
        if (item == null)
            return Json(new { found = false, message = $"Không tìm thấy sách đang mượn có mã vạch '{barcode.Trim()}'." });

        return Json(new { found = true, item });
    }

    [HttpGet]
    public async Task<IActionResult> LookupByMember(string memberCode)
    {
        if (string.IsNullOrWhiteSpace(memberCode))
            return Json(new { found = false, message = "Vui lòng nhập mã thẻ bạn đọc." });

        var items = (await _loanService.ListActiveBorrowedItemsAsync(memberCode: memberCode)).ToList();
        if (items.Count == 0)
            return Json(new { found = false, message = $"Bạn đọc '{memberCode.Trim()}' hiện không có sách nào đang mượn." });

        return Json(new { found = true, items });
    }

    [HttpGet]
    public async Task<IActionResult> LookupByLoanCode(string loanCode)
    {
        if (string.IsNullOrWhiteSpace(loanCode))
            return Json(new { found = false, message = "Vui lòng nhập mã phiếu mượn." });

        var items = (await _loanService.ListActiveBorrowedItemsAsync(loanCode: loanCode)).ToList();
        if (items.Count == 0)
            return Json(new { found = false, message = $"Không tìm thấy sách đang mượn thuộc phiếu '{loanCode.Trim()}'." });

        return Json(new { found = true, items });
    }

    [HttpGet]
    public async Task<IActionResult> ListAllBorrowed(string searchValue = "")
    {
        var items = await _loanService.ListActiveBorrowedItemsAsync(searchValue: searchValue);
        return Json(items);
    }

    public class ExtendRequest
    {
        public List<int> LoanItemIds { get; set; } = new();
        public int ExtraDays { get; set; } = 7;
    }

    [HttpPost]
    public async Task<IActionResult> ExtendSelected([FromBody] ExtendRequest req)
    {
        try
        {
            await _loanService.ExtendDueDateAsync(req.LoanItemIds, req.ExtraDays);
            return Json(new
            {
                success = true,
                message = $"Đã gia hạn thêm {req.ExtraDays} ngày cho {req.LoanItemIds.Count} cuốn sách."
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Returns]: {ex.Message}");
            return BadRequest(new { success = false, message = ErrorMessageHelper.ToVietnamese(ex) });
        }
    }

    [HttpPost]
    public async Task<IActionResult> ProcessReturn([FromBody] List<ReturnItemInput> inputs)
    {
        try
        {
            var summary = await _loanService.ReturnItemsAsync(inputs);

            var receipt = new ReturnReceiptDTO
            {
                ReturnedAt = DateTime.Now,
                EmployeeName = User.GetUserData()?.DisplayName ?? "Thủ thư",
                ReturnedCount = summary.ReturnedCount,
                LostCount = summary.LostCount,
                TotalFine = summary.TotalFine,
                Items = summary.Items
            };
            HttpContext.Session.SetString(SessionReturnReceiptKey, JsonSerializer.Serialize(receipt));

            return Json(new
            {
                success = true,
                summary,
                receiptUrl = Url.Action("PrintReceipt", "Returns"),
                message = $"Hoàn tất: Trả {summary.ReturnedCount} cuốn, Báo mất {summary.LostCount} cuốn. Tổng tiền phạt: {summary.TotalFine:N0} VNĐ."
            });
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Returns]: {ex.Message}");
            return BadRequest(new { success = false, message = ErrorMessageHelper.ToVietnamese(ex) });
        }
    }

    [HttpGet]
    public IActionResult PrintReceipt()
    {
        var raw = HttpContext.Session.GetString(SessionReturnReceiptKey);
        if (string.IsNullOrEmpty(raw))
            return RedirectToAction("Index");

        var receipt = JsonSerializer.Deserialize<ReturnReceiptDTO>(raw);
        if (receipt == null)
            return RedirectToAction("Index");

        return View(receipt);
    }
}