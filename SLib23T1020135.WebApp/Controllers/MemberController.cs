using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.WebApp.AppCodes;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize(Roles = $"{WebUserRoles.Administrator}")]
public class MemberController(MemberService _memberService, MemberTypeService _memberTypeService) : Controller
{
    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 10,
        string searchValue = "",
        int memberTypeId = 0,
        string memberStatus = "")
    {
        try
        {
            var (data, totalCount) = await _memberService.ListAsync(page, pageSize, searchValue, memberTypeId, memberStatus);

            int pageCount = (int)Math.Ceiling((double)totalCount / pageSize);
            if (pageCount == 0) pageCount = 1;

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.PageCount = pageCount;
            ViewBag.SearchValue = searchValue;
            ViewBag.MemberTypeId = memberTypeId;
            ViewBag.MemberStatus = memberStatus;
            ViewBag.MemberTypes = await _memberTypeService.ListAsync();

            return View(data);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Bạn đọc]: {ex.Message}");
            return Content("ERROR");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        try
        {
            ViewBag.Title = "Bổ sung bạn đọc mới";
            ViewBag.MemberTypes = await _memberTypeService.ListAsync();

            var model = new MemberDTO()
            {
                MemberId = 0,
                RegisteredAt = DateTime.Now,
                ExpiredAt = DateTime.Now.AddYears(1),
                MemberStatus = "Active"
            };
            return View("Edit", model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Create Bạn đọc]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            ViewBag.Title = "Cập nhật thông tin bạn đọc";
            var model = await _memberService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            ViewBag.MemberTypes = await _memberTypeService.ListAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Bạn đọc]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveData(MemberDTO data)
    {
        try
        {
            if (data.MemberId == 0)
            {
                await _memberService.AddAsync(data);
                TempData["SuccessMessage"] = "Bổ sung bạn đọc mới thành công.";
            }
            else
            {
                await _memberService.UpdateAsync(data);
                TempData["SuccessMessage"] = "Cập nhật thông tin bạn đọc thành công.";
            }
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - SaveData Bạn đọc]: {ex.Message}");
            ModelState.AddModelError(string.Empty, ErrorMessageHelper.ToVietnamese(ex));
            ViewBag.Title = data.MemberId == 0 ? "Bổ sung bạn đọc mới" : "Cập nhật thông tin bạn đọc";
            ViewBag.MemberTypes = await _memberTypeService.ListAsync();
            return View("Edit", data);
        }
    }

    [HttpPost]
    public async Task<IActionResult> ToggleLock(int id)
    {
        try
        {
            string newStatus = await _memberService.ToggleLockAsync(id);
            TempData["SuccessMessage"] = newStatus == "Suspended"
                ? "Đã khóa thẻ bạn đọc thành công."
                : "Đã mở khóa thẻ bạn đọc thành công.";
            return RedirectToAction("Index");
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[CẢNH BÁO NGHIỆP VỤ - Khóa/Mở khóa Bạn đọc ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Khóa/Mở khóa Bạn đọc ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = "Không thể thay đổi trạng thái thẻ bạn đọc lúc này.";
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Renew(int id)
    {
        try
        {
            ViewBag.Title = "Gia hạn thẻ bạn đọc";
            var model = await _memberService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Renew Bạn đọc]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> Renew(int id, DateTime newExpiredAt)
    {
        try
        {
            await _memberService.RenewCardAsync(id, newExpiredAt);
            TempData["SuccessMessage"] = $"Gia hạn thẻ thành công đến ngày {newExpiredAt:dd/MM/yyyy}.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Renew POST Bạn đọc ID {id}]: {ex.Message}");
            ModelState.AddModelError(string.Empty, ErrorMessageHelper.ToVietnamese(ex));
            var model = await _memberService.GetAsync(id);
            if (model == null) return RedirectToAction("Index");
            ViewBag.Title = "Gia hạn thẻ bạn đọc";
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewBag.Title = "Xóa Độc giả";
            var model = await _memberService.GetAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Delete Bạn đọc]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ActionName("Delete")]
    public async Task<IActionResult> DeletePost(int id)
    {
        try
        {
            await _memberService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Xóa bạn đọc thành công.";
            return RedirectToAction("Index");
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[CẢNH BÁO NGHIỆP VỤ - Xóa Bạn đọc ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Xóa Bạn đọc ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = "Không thể xóa bạn đọc này do dữ liệu đang được sử dụng hoặc có lỗi hệ thống.";
            return RedirectToAction("Index");
        }
    }
}