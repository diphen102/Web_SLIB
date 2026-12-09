using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;

namespace SLib23T1020135.WebApp.Controllers;
[Authorize]

public class AccountController(EmployeeService _employeeService) : Controller
{
    [AllowAnonymous]
    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }

    [AllowAnonymous]
    [HttpPost]
    public async Task<IActionResult> Login(string username, string password)
    {
        WebUserData? userData = null;

        // 1. Kiểm tra tài khoản Quản trị viên (Admin) mặc định
        if (username == "admin@slib.com" && password == "123456")
        {
            userData = new WebUserData()
            {
                UserId = "0",
                UserName = "admin@slib.com",
                DisplayName = "Quản trị viên",
                Email = "admin@slib.com",
                Roles = new List<string>() { WebUserRoles.Administrator, WebUserRoles.Employee }
            };
        }
        else
        {
            // 2. Kiểm tra tài khoản nhân viên bình thường từ CSDL
            var employee = await _employeeService.AuthorizeAsync(username, password);
            if (employee != null)
            {
                userData = new WebUserData()
                {
                    UserId = employee.EmployeeId.ToString(),
                    UserName = employee.Email,
                    DisplayName = $"{employee.LastName} {employee.FirstName}",
                    Email = employee.Email,
                    Roles = new List<string>() { WebUserRoles.Employee }
                };
            }
        }

        if (userData == null)
        {
            ViewBag.UserName = username;
            ModelState.AddModelError("Error", "Đăng nhập thất bại. Vui lòng kiểm tra lại email, mật khẩu hoặc trạng thái làm việc.");
            return View();
        }

        // Đăng nhập (cấp giấy chứng nhận)
        await HttpContext.SignInAsync(userData.CreatePrincipal());

        // Quay về trang chủ
        return RedirectToAction("Index", "Home");
    }

    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return RedirectToAction("Login");
    }

    public IActionResult AccessDenied()
    {
        return View();
    }
}
