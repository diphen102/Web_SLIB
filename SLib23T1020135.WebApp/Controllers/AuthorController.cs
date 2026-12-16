using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.Entities;
using SLib23T1020135.WebApp.AppCodes;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize]

public class AuthorController(AuthorService _authorService) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _authorService.ListAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Tác giả]: {ex.Message}");
            return Content("ERROR");
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            ViewBag.Title = "Bổ sung tác giả mới";
            var model = new Author()
            {
                AuthorId = 0
            };
            return View("Edit", model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Create Tác giả]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            ViewBag.Title = "Cập nhật thông tin tác giả";
            var model = await _authorService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Tác giả]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveData(Author data)
    {
        try
        {
            if (string.IsNullOrWhiteSpace(data.AuthorName))
            {
                ModelState.AddModelError(nameof(data.AuthorName), "Tên tác giả không được để trống");
            }
            if (data.BirthDate.HasValue && data.BirthDate.Value > DateTime.Today)
            {
                ModelState.AddModelError(nameof(data.BirthDate), "Phải sinh trước ngày hôm nay");
            }

            if (!ModelState.IsValid)
            {
                ViewBag.Title = data.AuthorId == 0 ? "Bổ sung tác giả mới" : "Cập nhật thông tin tác giả";
                return View("Edit", data);
            }

            if (data.AuthorId == 0)
            {
                await _authorService.AddAsync(data);
                TempData["SuccessMessage"] = "Bổ sung tác giả mới thành công.";
            }
            else
            {
                await _authorService.UpdateAsync(data);
                TempData["SuccessMessage"] = "Cập nhật thông tin tác giả thành công.";
            }
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - SaveData Tác giả]: {ex.Message}");
            ModelState.AddModelError(string.Empty, ErrorMessageHelper.ToVietnamese(ex));
            ViewBag.Title = data.AuthorId == 0 ? "Bổ sung tác giả mới" : "Cập nhật thông tin tác giả";
            return View("Edit", data);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewBag.Title = "Xóa Tác giả";
            var model = await _authorService.GetAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Delete Tác giả]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    [ActionName("Delete")]
    public async Task<IActionResult> DeletePost(int id)
    {
        try
        {
            await _authorService.DeleteAsync(id);
            TempData["SuccessMessage"] = "Xóa tác giả thành công.";
            return RedirectToAction("Index");
        }
        catch (InvalidOperationException ex)
        {
            System.Diagnostics.Debug.WriteLine($"[CẢNH BÁO NGHIỆP VỤ - Xóa Tác giả ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Xóa Tác giả ID {id}]: {ex.Message}");
            TempData["ErrorMessage"] = "Không thể xóa tác giả này do dữ liệu đang được sử dụng hoặc có lỗi hệ thống.";
            return RedirectToAction("Index");
        }
    }
}