using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize]
public class LanguageController(LanguageService _languageService) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _languageService.ListAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Ngôn ngữ]: {ex.Message}");
            return Content("ERROR");
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            ViewBag.Title = "Bổ sung ngôn ngữ mới";
            var model = new Language()
            {
                LanguageId = 0,
                IsActive = true
            };
            return View("Edit", model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Create Ngôn ngữ]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            ViewBag.Title = "Cập nhật thông tin ngôn ngữ";
            var model = await _languageService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Ngôn ngữ]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveData(Language data)
    {
        try
        {
            if (data.LanguageId == 0)
            {
                await _languageService.AddAsync(data);
            }
            else
            {
                await _languageService.UpdateAsync(data);
            }
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - SaveData Ngôn ngữ]: {ex.Message}");
            ViewBag.Title = data.LanguageId == 0 ? "Bổ sung ngôn ngữ mới" : "Cập nhật thông tin ngôn ngữ";
            return View("Edit", data);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewBag.Title = "Xóa Ngôn ngữ";
            var model = await _languageService.GetAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Delete Ngôn ngữ]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int languageId)
    {
        try
        {
            await _languageService.DeleteAsync(languageId);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - DeleteConfirmed Ngôn ngữ ID {languageId}]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }
}