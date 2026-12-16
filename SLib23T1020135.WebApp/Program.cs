using Microsoft.AspNetCore.Localization;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.DataLayer.Interfaces;
using SLib23T1020135.DataLayer.SQLServer;
using SLib23T1020135.Models.Entities;
using System.Globalization;
using Microsoft.AspNetCore.Authentication.Cookies;

var builder = WebApplication.CreateBuilder(args);
// Đăng ký DbHelper
builder.Services.AddSingleton<DbHelper>();

// Đăng ký AuthorRepository
builder.Services.AddScoped<IAuthorRepository, AuthorRepository>();

// Đăng ký AuthorService
builder.Services.AddScoped<AuthorService>();

// Add services to the container.
builder.Services.AddControllersWithViews();

// Đăng ký Repository cho Nhà xuất bản
builder.Services.AddScoped<IPublisherRepository, PublisherRepository>();

// Đăng ký Service cho Nhà xuất bản
builder.Services.AddScoped<PublisherService>();

builder.Services.AddScoped<ICategoryRepository, CategoryRepository>();
builder.Services.AddScoped<CategoryService>();

builder.Services.AddScoped<ILocationRepository, LocationRepository>();
builder.Services.AddScoped<LocationService>();

builder.Services.AddScoped<ILanguageRepository, LanguageRepository>();
builder.Services.AddScoped<LanguageService>();

builder.Services.AddScoped<IMemberTypeRepository, MemberTypeRepository>();
builder.Services.AddScoped<MemberTypeService>();

builder.Services.AddScoped<IEmployeeRepository, EmployeeRepository>();
builder.Services.AddScoped<EmployeeService>();

builder.Services.AddScoped<IMemberRepository, MemberRepository>();
builder.Services.AddScoped<MemberService>();

builder.Services.AddScoped<IBookRepository, BookRepository>();
builder.Services.AddScoped<BookService>();

builder.Services.AddScoped<ILoanRepository, LoanRepository>();
builder.Services.AddScoped<LoanService>();

// Bật Session để lưu Phiếu tạm / Chờ lấy (Kho đóng giai đoạn 1)
builder.Services.AddDistributedMemoryCache();
builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromHours(4);
    options.Cookie.HttpOnly = true;
    options.Cookie.IsEssential = true;
});

builder.Services.AddHttpClient();

// 1. Cấu hình Authentication bằng Cookie
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.LoginPath = "/Account/Login";                 // Đường dẫn tự chuyển tới khi chưa đăng nhập
        options.AccessDeniedPath = "/Account/AccessDenied";   // Đường dẫn chuyển tới khi không đủ quyền (Role)
        options.Cookie.Name = "SLib23T1020135.Auth";          // Tên cookie lưu trên trình duyệt
        //options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
        options.Cookie.SecurePolicy = CookieSecurePolicy.SameAsRequest;
        options.Cookie.SameSite = SameSiteMode.Lax;
        options.ExpireTimeSpan = TimeSpan.FromHours(8);       // Thời gian duy trì đăng nhập
        options.SlidingExpiration = true;                     // Tự động gia hạn thời gian nếu người dùng còn thao tác
    });

// 2. Cấu hình Authorization (Phân quyền)
builder.Services.AddAuthorization();

var app = builder.Build();

// 1. Khởi tạo culture Việt Nam
var culture = new CultureInfo("vi-VN");

// 2. Thiết lập cấu hình Localization
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(culture),
    SupportedCultures = new[] { culture },
    SupportedUICultures = new[] { culture }
});

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
}
app.UseStaticFiles();

app.UseRouting();

app.UseSession(); // Kích hoạt Session

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
