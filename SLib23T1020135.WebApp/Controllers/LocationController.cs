using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize]
public class LocationController(LocationService _locationService) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _locationService.ListAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Vị trí lưu trữ]: {ex.Message}");
            return Content("ERROR");
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            ViewBag.Title = "Bổ sung vị trí lưu trữ mới";
            var model = new Location()
            {
                LocationId = 0
            };
            return View("Edit", model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Create Vị trí lưu trữ]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            ViewBag.Title = "Cập nhật thông tin vị trí lưu trữ";
            var model = await _locationService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Vị trí lưu trữ]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveData(Location data)
    {
        try
        {
            if (data.LocationId == 0)
            {
                await _locationService.AddAsync(data);
            }
            else
            {
                await _locationService.UpdateAsync(data);
            }
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - SaveData Vị trí lưu trữ]: {ex.Message}");
            ViewBag.Title = data.LocationId == 0 ? "Bổ sung vị trí lưu trữ mới" : "Cập nhật thông tin vị trí lưu trữ";
            return View("Edit", data);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewBag.Title = "Xóa Vị trí lưu trữ";
            var model = await _locationService.GetAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Delete Vị trí lưu trữ]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int locationId)
    {
        try
        {
            await _locationService.DeleteAsync(locationId);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - DeleteConfirmed Vị trí lưu trữ ID {locationId}]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }
}