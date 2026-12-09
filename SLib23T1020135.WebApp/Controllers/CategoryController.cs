using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize]

public class CategoryController(CategoryService _categoryService) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _categoryService.ListAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Phân loại sách]: {ex.Message}");
            return Content("ERROR");
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            ViewBag.Title = "Bổ sung phân loại sách mới";
            var model = new Category()
            {
                CategoryId = 0,
                IsActive = true
            };
            return View("Edit", model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Create Phân loại sách]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            ViewBag.Title = "Cập nhật thông tin phân loại sách";
            var model = await _categoryService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Phân loại sách]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveData(Category data)
    {
        try
        {
            if (data.CategoryId == 0)
            {
                await _categoryService.AddAsync(data);
            }
            else
            {
                await _categoryService.UpdateAsync(data);
            }
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - SaveData Phân loại sách]: {ex.Message}");
            ViewBag.Title = data.CategoryId == 0 ? "Bổ sung phân loại sách mới" : "Cập nhật thông tin phân loại sách";
            return View("Edit", data);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewBag.Title = "Xóa Phân loại sách";
            var model = await _categoryService.GetAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Delete Phân loại sách]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int categoryId)
    {
        try
        {
            await _categoryService.DeleteAsync(categoryId);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - DeleteConfirmed Phân loại sách ID {categoryId}]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }
}