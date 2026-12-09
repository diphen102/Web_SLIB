using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.Entities;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize]
public class MemberTypeController(MemberTypeService _memberTypeService) : Controller
{
    public async Task<IActionResult> Index()
    {
        try
        {
            var model = await _memberTypeService.ListAsync();
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Loại bạn đọc]: {ex.Message}");
            return Content("ERROR");
        }
    }

    [HttpGet]
    public IActionResult Create()
    {
        try
        {
            ViewBag.Title = "Bổ sung loại bạn đọc mới";
            var model = new MemberType()
            {
                MemberTypeId = 0
            };
            return View("Edit", model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Create Loại bạn đọc]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            ViewBag.Title = "Cập nhật thông tin loại bạn đọc";
            var model = await _memberTypeService.GetAsync(id);
            if (model == null)
                return RedirectToAction("Index");
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Loại bạn đọc]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> SaveData(MemberType data)
    {
        try
        {
            if (data.MemberTypeId == 0)
            {
                await _memberTypeService.AddAsync(data);
            }
            else
            {
                await _memberTypeService.UpdateAsync(data);
            }
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - SaveData Loại bạn đọc]: {ex.Message}");
            ViewBag.Title = data.MemberTypeId == 0 ? "Bổ sung loại bạn đọc mới" : "Cập nhật thông tin loại bạn đọc";
            return View("Edit", data);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            ViewBag.Title = "Xóa Loại bạn đọc";
            var model = await _memberTypeService.GetAsync(id);
            if (model == null)
            {
                return RedirectToAction("Index");
            }
            return View(model);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Delete Loại bạn đọc]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }

    [HttpPost]
    public async Task<IActionResult> DeleteConfirmed(int memberTypeId)
    {
        try
        {
            await _memberTypeService.DeleteAsync(memberTypeId);
            return RedirectToAction("Index");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - DeleteConfirmed Loại bạn đọc ID {memberTypeId}]: {ex.Message}");
            return RedirectToAction("Index");
        }
    }
}