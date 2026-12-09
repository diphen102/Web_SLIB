using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize]
public class PublisherController(PublisherService _publisherService) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _publisherService.ListAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Nhà xuất bản]: {ex.Message}");
            return Content("ERROR");
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            ViewBag.Title = "Bổ sung nhà xuất bản mới";
            var model = new Publisher()
            {
                PublisherId = 0,
                IsActive = true
            };
            return View("Edit", model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Create Nhà xuất bản]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            ViewBag.Title = "Cập nhật thông tin nhà xuất bản";
            var model = await _publisherService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Nhà xuất bản]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveData(Publisher data)
    {
        try
        {
            if (data.PublisherId == 0)
            {
                await _publisherService.AddAsync(data);
            }
            else
            {
                await _publisherService.UpdateAsync(data);
            }
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - SaveData Nhà xuất bản]: {ex.Message}");
            ViewBag.Title = data.PublisherId == 0 ? "Bổ sung nhà xuất bản mới" : "Cập nhật thông tin nhà xuất bản";
            return View("Edit", data);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewBag.Title = "Xóa Nhà xuất bản";
            var model = await _publisherService.GetAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Delete Nhà xuất bản]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int publisherId)
    {
        try
        {
            await _publisherService.DeleteAsync(publisherId);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - DeleteConfirmed Nhà xuất bản ID {publisherId}]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }
}