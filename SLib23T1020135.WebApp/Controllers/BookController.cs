using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SLib23T1020135.BusinessLayer;
using SLib23T1020135.Models.DTOs;
using SLib23T1020135.Models.Entities;
using SLib23T1020135.WebApp.AppCodes;
using System;
using System.Text.Json;
using System.Threading.Tasks;

namespace SLib23T1020135.WebApp.Controllers
{
    [Authorize]
    public class BookController(
        BookService _bookService,
        PublisherService _publisherService,
        LanguageService _languageService,
        AuthorService _authorService,
        CategoryService _categoryService,
        LocationService _locationService,
        IHttpClientFactory _httpClientFactory,
        IConfiguration _configuration) : Controller
    {
        public async Task<IActionResult> Index(
            int page = 1,
            int pageSize = 10,
            string searchValue = "",
            int publisherId = 0,
            int languageId = 0,
            int categoryId = 0,
            bool? isActive = true)
        {
            try
            {
                var (data, totalCount) = await _bookService.ListAsync(
                    page, pageSize, searchValue, publisherId, languageId, categoryId, isActive);

                int pageCount = (int)Math.Ceiling((double)totalCount / pageSize);
                if (pageCount == 0) pageCount = 1;

                ViewBag.Page = page;
                ViewBag.PageSize = pageSize;
                ViewBag.TotalCount = totalCount;
                ViewBag.PageCount = pageCount;
                ViewBag.SearchValue = searchValue;
                ViewBag.PublisherId = publisherId;
                ViewBag.LanguageId = languageId;
                ViewBag.CategoryId = categoryId;
                ViewBag.IsActive = isActive;

                ViewBag.Publishers = await _publisherService.ListAsync();
                ViewBag.Languages = await _languageService.ListAsync();
                ViewBag.Categories = await _categoryService.ListAsync();

                return View(data);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Index Sách]: {ex.Message}");
                return Content("ERROR");
            }
        }

        [HttpGet]
        public async Task<IActionResult> Create()
        {
            ViewBag.Title = "Bổ sung đầu sách mới";
            ViewBag.Publishers = await _publisherService.ListAsync();
            ViewBag.Languages = await _languageService.ListAsync();

            return View(new Book { IsActive = true });
        }

        [HttpPost]
        public async Task<IActionResult> Create(Book data, string saveAction = "edit")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data.Title))
                {
                    ModelState.AddModelError(nameof(data.Title), "Tên sách không được để trống.");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Title = "Bổ sung đầu sách mới";
                    ViewBag.Publishers = await _publisherService.ListAsync();
                    ViewBag.Languages = await _languageService.ListAsync();
                    return View(data);
                }

                int newId = await _bookService.AddAsync(data);

                if (saveAction == "new")
                {
                    TempData["SuccessMessage"] = $"Đã lưu đầu sách '{data.Title}'. Mời nhập đầu sách tiếp theo.";
                    return RedirectToAction("Create");
                }

                TempData["SuccessMessage"] = "Đã lưu đầu sách mới. Tiếp tục cập nhật thông tin chi tiết, tác giả và phân loại.";
                return RedirectToAction("Edit", new { id = newId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ErrorMessageHelper.ToVietnamese(ex));
                ViewBag.Title = "Bổ sung đầu sách mới";
                ViewBag.Publishers = await _publisherService.ListAsync();
                ViewBag.Languages = await _languageService.ListAsync();
                return View(data);
            }
        }

        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            try
            {
                ViewBag.Title = "Cập nhật thông tin đầu sách";
                var model = await _bookService.GetAsync(id);
                if (model == null)
                    return RedirectToAction("Index");

                await LoadEditDataAsync(id);
                return View(model);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[LỖI HỆ THỐNG - Edit Sách]: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BookDTO data)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(data.Title))
                {
                    ModelState.AddModelError(nameof(data.Title), "Tên sách không được để trống.");
                }

                if (!ModelState.IsValid)
                {
                    ViewBag.Title = "Cập nhật thông tin đầu sách";
                    await LoadEditDataAsync(data.BookId);
                    return View(data);
                }

                await _bookService.UpdateAsync(data);
                TempData["SuccessMessage"] = "Cập nhật thông tin đầu sách thành công.";
                return RedirectToAction("Edit", new { id = data.BookId });
            }
            catch (Exception ex)
            {
                ModelState.AddModelError(string.Empty, ErrorMessageHelper.ToVietnamese(ex));
                ViewBag.Title = "Cập nhật thông tin đầu sách";
                await LoadEditDataAsync(data.BookId);
                return View(data);
            }
        }

        [HttpPost]
        public async Task<IActionResult> Delete(int id)
        {
            try
            {
                await _bookService.SoftDeleteAsync(id);
                TempData["SuccessMessage"] = "Đã xóa đầu sách (đánh dấu ngừng hoạt động).";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public async Task<IActionResult> Restore(int id)
        {
            try
            {
                await _bookService.RestoreAsync(id);
                TempData["SuccessMessage"] = "Đã khôi phục đầu sách hoạt động trở lại.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            }
            return RedirectToAction("Index", new { isActive = false });
        }

        #region Lưu danh sách Tác giả & Phân loại (Dual-List)

        [HttpPost]
        public async Task<IActionResult> SaveAuthors(int bookId, List<int> authorIds)
        {
            try
            {
                await _bookService.SyncAuthorsAsync(bookId, authorIds);
                TempData["SuccessMessage"] = "Đã cập nhật danh sách tác giả của đầu sách.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            }
            return RedirectToAction("Edit", new { id = bookId });
        }

        [HttpPost]
        public async Task<IActionResult> SaveCategories(int bookId, List<int> categoryIds)
        {
            try
            {
                await _bookService.SyncCategoriesAsync(bookId, categoryIds);
                TempData["SuccessMessage"] = "Đã cập nhật danh sách phân loại của đầu sách.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            }
            return RedirectToAction("Edit", new { id = bookId });
        }

        #endregion

        #region Luồng Đầu sách -> Sách vật lý (BookCopy)

        [HttpGet]
        public async Task<IActionResult> Copies(int id)
        {
            var book = await _bookService.GetAsync(id);
            if (book == null)
                return RedirectToAction("Index");

            ViewBag.Book = book;
            ViewBag.Locations = await _locationService.ListAsync();
            var copies = await _bookService.ListCopiesAsync(id);
            return View(copies);
        }

        [HttpPost]
        public async Task<IActionResult> SaveCopy(BookCopy data)
        {
            try
            {
                if (data.BookCopyId == 0)
                {
                    await _bookService.AddCopyAsync(data);
                    TempData["SuccessMessage"] = $"Đã bổ sung bản sao mã vạch '{data.Barcode}'.";
                }
                else
                {
                    await _bookService.UpdateCopyAsync(data);
                    TempData["SuccessMessage"] = $"Đã cập nhật bản sao mã vạch '{data.Barcode}'.";
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            }
            return RedirectToAction("Copies", new { id = data.BookId });
        }

        [HttpPost]
        public async Task<IActionResult> AddCopiesBatch(
            int bookId,
            string barcodePrefix,
            int startNumber,
            int quantity,
            int? locationId,
            DateTime? acquisitionDate,
            decimal? acquisitionPrice,
            string copyCondition,
            string? notes)
        {
            try
            {
                int addedCount = await _bookService.AddCopiesBatchAsync(
                    bookId, barcodePrefix, startNumber, quantity,
                    locationId, acquisitionDate, acquisitionPrice, copyCondition, notes);

                TempData["SuccessMessage"] = $"Đã nhập kho thành công {addedCount} bản sao sách.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            }
            return RedirectToAction("Copies", new { id = bookId });
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCopiesBatch(
            int bookId,
            int[] copyIds,
            string? locationOption,
            string? copyCondition,
            string? copyStatus,
            bool updateNotes,
            string? notes)
        {
            try
            {
                bool updateLocation = false;
                int? locationId = null;

                if (!string.IsNullOrWhiteSpace(locationOption))
                {
                    updateLocation = true;
                    if (int.TryParse(locationOption, out int parsedLoc) && parsedLoc > 0)
                        locationId = parsedLoc;
                }

                int updatedCount = await _bookService.UpdateCopiesBatchAsync(
                    copyIds, updateLocation, locationId, copyCondition, copyStatus, updateNotes, notes);

                TempData["SuccessMessage"] = $"Đã cập nhật hàng loạt {updatedCount} bản sao sách.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            }
            return RedirectToAction("Copies", new { id = bookId });
        }

        [HttpPost]
        public async Task<IActionResult> DeleteCopy(int bookCopyId, int bookId)
        {
            try
            {
                await _bookService.DeleteCopyAsync(bookCopyId);
                TempData["SuccessMessage"] = "Đã xóa bản sao sách.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = ErrorMessageHelper.ToVietnamese(ex);
            }
            return RedirectToAction("Copies", new { id = bookId });
        }

        [HttpGet]
        public async Task<IActionResult> LookupIsbn(string isbn)
        {
            if (string.IsNullOrWhiteSpace(isbn))
                return Json(new { success = false, message = "Vui lòng nhập mã ISBN." });

            string cleanIsbn = isbn.Replace("-", "").Replace(" ", "").Trim().ToUpperInvariant();

            if (!IsValidIsbn(cleanIsbn))
                return Json(new { success = false, message = "Mã ISBN không hợp lệ (sai định dạng hoặc sai check digit ISBN-10/ISBN-13)." });

            try
            {
                var client = _httpClientFactory.CreateClient();
                client.Timeout = TimeSpan.FromSeconds(8);
                client.DefaultRequestHeaders.UserAgent.ParseAdd("SLib23T1020135/1.0 (LibraryApp)");

                var errors = new List<string>();

                // 1. Thử Google Books API
                string? googleApiKey = _configuration["GoogleBooks:ApiKey"];
                var bookData = await FetchFromGoogleBooksAsync(client, cleanIsbn, googleApiKey, errors);

                // 2. Thử Open Library Books API (dùng bibkeys để tránh bản ghi spam từ search.json)
                if (bookData == null)
                    bookData = await FetchFromOpenLibraryAsync(client, cleanIsbn, errors);

                if (bookData == null)
                {
                    string detail = errors.Count > 0 ? $" [Chi tiết: {string.Join("; ", errors)}]" : "";
                    return Json(new
                    {
                        success = false,
                        message = $"ISBN hợp lệ nhưng không tìm thấy thông tin trên Google Books / Open Library.{detail} Bạn có thể nhập tay."
                    });
                }

                return Json(new { success = true, data = bookData });
            }
            catch (TaskCanceledException)
            {
                return Json(new { success = false, message = "Hết thời gian kết nối tới dịch vụ tra cứu ISBN." });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"[Lỗi LookupIsbn]: {ex.Message}");
                return Json(new { success = false, message = ErrorMessageHelper.ToVietnamese(ex) });
            }
        }

        private static bool IsValidIsbn(string isbn)
        {
            if (isbn.Length == 10)
            {
                int sum = 0;
                for (int i = 0; i < 9; i++)
                {
                    if (!char.IsDigit(isbn[i])) return false;
                    sum += (isbn[i] - '0') * (10 - i);
                }
                char last = isbn[9];
                if (last == 'X') sum += 10;
                else if (char.IsDigit(last)) sum += (last - '0');
                else return false;

                return sum % 11 == 0;
            }

            if (isbn.Length == 13)
            {
                if (!isbn.StartsWith("978") && !isbn.StartsWith("979"))
                    return false;

                int sum = 0;
                for (int i = 0; i < 13; i++)
                {
                    if (!char.IsDigit(isbn[i])) return false;
                    int weight = (i % 2 == 0) ? 1 : 3;
                    sum += (isbn[i] - '0') * weight;
                }
                return sum % 10 == 0;
            }

            return false;
        }

        private static async Task<object?> FetchFromGoogleBooksAsync(HttpClient client, string isbn, string? apiKey, List<string> errors)
        {
            var url = string.IsNullOrWhiteSpace(apiKey)
                ? $"https://www.googleapis.com/books/v1/volumes?q=isbn:{isbn}"
                : $"https://www.googleapis.com/books/v1/volumes?q=isbn:{isbn}&key={Uri.EscapeDataString(apiKey)}";
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                errors.Add($"Google Books HTTP {(int)response.StatusCode}");
                return null;
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            if (!doc.RootElement.TryGetProperty("items", out var items) || items.GetArrayLength() == 0)
                return null;

            var info = items[0].GetProperty("volumeInfo");

            string title = info.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "";
            string subtitle = info.TryGetProperty("subtitle", out var st) ? st.GetString() ?? "" : "";
            string publisher = info.TryGetProperty("publisher", out var pub) ? pub.GetString() ?? "" : "";
            string description = info.TryGetProperty("description", out var desc) ? desc.GetString() ?? "" : "";
            string language = info.TryGetProperty("language", out var lang) ? lang.GetString() ?? "" : "";
            int? pageCount = info.TryGetProperty("pageCount", out var pc) && pc.TryGetInt32(out int p) ? p : null;

            short? publicationYear = null;
            if (info.TryGetProperty("publishedDate", out var pd))
            {
                var pdStr = pd.GetString();
                if (!string.IsNullOrEmpty(pdStr) && pdStr.Length >= 4 && short.TryParse(pdStr[..4], out short y))
                    publicationYear = y;
            }

            string coverUrl = "";
            if (info.TryGetProperty("imageLinks", out var img) && img.TryGetProperty("thumbnail", out var thumb))
                coverUrl = thumb.GetString()?.Replace("http://", "https://") ?? "";

            var authors = new List<string>();
            if (info.TryGetProperty("authors", out var authArr) && authArr.ValueKind == JsonValueKind.Array)
            {
                foreach (var a in authArr.EnumerateArray())
                {
                    var name = a.GetString();
                    if (!string.IsNullOrWhiteSpace(name)) authors.Add(name);
                }
            }

            return new
            {
                isbn,
                title,
                subtitle,
                publisherName = publisher,
                languageCode = language,
                publicationYear,
                pageCount,
                description,
                coverImagePath = coverUrl,
                authors
            };
        }

        private static async Task<object?> FetchFromOpenLibraryAsync(HttpClient client, string isbn, List<string> errors)
        {
            var url = $"https://openlibrary.org/api/books?bibkeys=ISBN:{isbn}&format=json&jscmd=data";
            var response = await client.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                errors.Add($"OpenLibrary Books HTTP {(int)response.StatusCode}");
                return null;
            }

            using var stream = await response.Content.ReadAsStreamAsync();
            using var doc = await JsonDocument.ParseAsync(stream);

            if (!doc.RootElement.TryGetProperty($"ISBN:{isbn}", out var book))
                return null;

            string title = book.TryGetProperty("title", out var t) ? t.GetString() ?? "" : "";
            string subtitle = book.TryGetProperty("subtitle", out var st) ? st.GetString() ?? "" : "";
            int? pageCount = book.TryGetProperty("number_of_pages", out var pc) && pc.TryGetInt32(out int p) ? p : null;

            short? publicationYear = null;
            if (book.TryGetProperty("publish_date", out var pd))
            {
                var pdStr = pd.GetString() ?? "";
                var match = System.Text.RegularExpressions.Regex.Match(pdStr, @"\b(1\d{3}|20\d{2})\b");
                if (match.Success && short.TryParse(match.Value, out short y))
                    publicationYear = y;
            }

            string publisher = "";
            if (book.TryGetProperty("publishers", out var pubs) && pubs.GetArrayLength() > 0)
                publisher = pubs[0].TryGetProperty("name", out var pn) ? pn.GetString() ?? "" : "";

            string coverUrl = "";
            if (book.TryGetProperty("cover", out var cov))
            {
                if (cov.TryGetProperty("medium", out var med)) coverUrl = med.GetString() ?? "";
                else if (cov.TryGetProperty("small", out var sm)) coverUrl = sm.GetString() ?? "";
            }

            var authors = new List<string>();
            if (book.TryGetProperty("authors", out var authArr))
            {
                foreach (var a in authArr.EnumerateArray())
                {
                    if (a.TryGetProperty("name", out var an) && !string.IsNullOrWhiteSpace(an.GetString()))
                        authors.Add(an.GetString()!);
                }
            }

            return new
            {
                isbn,
                title,
                subtitle,
                publisherName = publisher,
                languageCode = "",
                publicationYear,
                pageCount,
                description = "",
                coverImagePath = coverUrl,
                authors
            };
        }

        #endregion

        private async Task LoadEditDataAsync(int bookId)
        {
            ViewBag.Publishers = await _publisherService.ListAsync();
            ViewBag.Languages = await _languageService.ListAsync();
            ViewBag.AllAuthors = await _authorService.ListAsync();
            ViewBag.AllCategories = await _categoryService.ListAsync();

            ViewBag.BookAuthors = await _bookService.ListAuthorsAsync(bookId);
            ViewBag.BookCategories = await _bookService.ListCategoriesAsync(bookId);
        }
    }
}