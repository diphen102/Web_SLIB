using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.Entities;
using SLib23T1020135.WebApp.AppCodes;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize(Roles = $"{WebUserRoles.Administrator}")]

public class EmployeeController(EmployeeService _employeeService) : Controller
{
    public async Task<IActionResult> Index(
        int page = 1,
        int pageSize = 10,
        string searchValue = "",
        bool? isWorking = null)
    {
        try
        {
            var (data, totalCount) = await _employeeService.ListAsync(page, pageSize, searchValue, isWorking);

            int pageCount = (int)Math.Ceiling((double)totalCount / pageSize);
            if (pageCount == 0) pageCount = 1;

            ViewBag.Page = page;
            ViewBag.PageSize = pageSize;
            ViewBag.TotalCount = totalCount;
            ViewBag.PageCount = pageCount;
            ViewBag.SearchValue = searchValue;
            ViewBag.IsWorking = isWorking;

            return View(data);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Nhân viên]: {ex.Message}");
            return Content("ERROR");
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            ViewBag.Title = "Bổ sung nhân viên mới";
            var model = new Employee()
            {
                EmployeeId = 0,
                IsWorking = true
            };
            return View("Edit", model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Create Nhân viên]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            ViewBag.Title = "Cập nhật thông tin nhân viên";
            var model = await _employeeService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Nhân viên]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveData(Employee data)
    {
        try
        {
            if (data.EmployeeId == 0)
            {
                await _employeeService.AddAsync(data);
                TempData["SuccessMessage"] = "Bổ sung nhân viên mới thành công.";
            }
            else
            {
                await _employeeService.UpdateAsync(data);
                TempData["SuccessMessage"] = "Cập nhật thông tin nhân viên thành công.";
            }
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - SaveData Nhân viên]: {ex.Message}");
            ModelState.AddModelError(string.Empty, ErrorMessageHelper.ToVietnamese(ex));
            ViewBag.Title = data.EmployeeId == 0 ? "Bổ sung nhân viên mới" : "Cập nhật thông tin nhân viên";
            return View("Edit", data);
        }
    }

    [HttpPost]
    public async Task<IActionResult> ToggleStatus(int id)
    {
        try
        {
            bool newStatus = await _employeeService.ToggleWorkingStatusAsync(id);
            TempData["SuccessMessage"] = newStatus
                ? "Đã khôi phục trạng thái đang làm việc cho nhân viên."
                : "Đã chuyển nhân viên sang trạng thái nghỉ việc.";
            return RedirectToAction("Index");
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[CẢNH BÁO NGHIỆP VỤ - Đổi trạng thái Nhân viên ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Đổi trạng thái Nhân viên ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = "Không thể thay đổi trạng thái làm việc của nhân viên lúc này.";
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> ResetPassword(int id)
    {
        try
        {
            ViewBag.Title = "Đặt lại mật khẩu nhân viên";
            var model = await _employeeService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");

            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - ResetPassword GET Nhân viên]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> ResetPassword(int id, string newPassword, string confirmPassword)
    {
        try
        {
            await _employeeService.ResetPasswordAsync(id, newPassword, confirmPassword);
            TempData["SuccessMessage"] = "Đặt lại mật khẩu cho nhân viên thành công.";
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - ResetPassword POST Nhân viên ID {id}]: {ex.Message}");
            ModelState.AddModelError(string.Empty, ErrorMessageHelper.ToVietnamese(ex));
            var model = await _employeeService.GetAsync(id);
            if (model == null) return RedirectToAction("Index");
            ViewBag.Title = "Đặt lại mật khẩu nhân viên";
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewBag.Title = "Xóa Nhân viên";
            var model = await _employeeService.GetAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Delete Nhân viên]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ActionName("Delete")]
    public async Task<IActionResult> DeletePost(int id)
    {
        try
        {
            await _employeeService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Xóa nhân viên thành công.";
            return RedirectToAction("Index");
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[CẢNH BÁO NGHIỆP VỤ - Xóa Nhân viên ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Xóa Nhân viên ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = "Không thể xóa nhân viên này do dữ liệu đang được sử dụng hoặc có lỗi hệ thống.";
            return RedirectToAction("Index");
        }
    }
}