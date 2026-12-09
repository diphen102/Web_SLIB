document.addEventListener("DOMContentLoaded", function () {
    const isbnInput = document.getElementById("ISBN");
    const btnLookup = document.getElementById("btnLookupIsbn");
    const statusBox = document.getElementById("isbnLookupStatus");

    if (!isbnInput || !btnLookup) return;

    async function lookupIsbn() {
        const isbn = isbnInput.value.trim();
        if (!isbn) {
            showStatus("Vui lòng nhập mã ISBN trước khi kiểm tra.", "text-warning");
            isbnInput.focus();
            return;
        }

        btnLookup.disabled = true;
        const originalHtml = btnLookup.innerHTML;
        btnLookup.innerHTML = '<span class="spinner-border spinner-border-sm me-1"></span>Đang tra...';
        showStatus("Đang kiểm tra và tải thông tin sách...", "text-muted");

        try {
            const res = await fetch(`/Book/LookupIsbn?isbn=${encodeURIComponent(isbn)}`);
            const result = await res.json();

            if (!result.success) {
                showStatus(result.message || "Không tìm thấy thông tin sách.", "text-danger");
                return;
            }

            const d = result.data;
            const isEditPage = !!document.getElementById("BookId");

            if (isEditPage && document.getElementById("Title")?.value.trim()) {
                if (!confirm("Tìm thấy thông tin sách từ ISBN. Bạn có muốn ghi đè các trường hiện tại không?")) {
                    showStatus("Đã kiểm tra ISBN hợp lệ (giữ nguyên dữ liệu hiện tại).", "text-success");
                    return;
                }
            }

            setVal("ISBN", d.isbn);
            setVal("Title", d.title);
            setVal("Subtitle", d.subtitle);
            setVal("PublicationYear", d.publicationYear);
            setVal("PageCount", d.pageCount);
            setVal("Description", d.description);
            setVal("CoverImagePath", d.coverImagePath);

            // Tự chọn Nhà xuất bản nếu tên khớp trong <select>
            const matchedPub = selectOptionByText("PublisherId", d.publisherName);
            // Tự chọn Ngôn ngữ theo mã (vi -> Tiếng Việt, en -> Tiếng Anh / English)
            const langMap = { vi: "việt", en: "anh", fr: "pháp", ja: "nhật", zh: "trung" };
            const langKeyword = langMap[(d.languageCode || "").toLowerCase()] || d.languageCode;
            const matchedLang = selectOptionByText("LanguageId", langKeyword);

            // Hiển thị thông tin gợi ý thêm (tác giả, NXB nếu chưa có trong DB)
            const hints = [];
            if (d.authors && d.authors.length > 0) hints.push(`Tác giả: ${d.authors.join(", ")}`);
            if (d.publisherName && !matchedPub) hints.push(`NXB gợi ý: ${d.publisherName}`);
            if (d.languageCode && !matchedLang) hints.push(`Ngôn ngữ: ${d.languageCode}`);

            const hintText = hints.length > 0 ? ` (${hints.join(" | ")})` : "";
            showStatus(`Đã lấy thông tin thành công!${hintText}`, "text-success");
        } catch (err) {
            console.error(err);
            showStatus("Lỗi kết nối khi tra cứu ISBN.", "text-danger");
        } finally {
            btnLookup.disabled = false;
            btnLookup.innerHTML = originalHtml;
        }
    }

    function setVal(id, value) {
        const el = document.getElementById(id);
        if (el && value !== null && value !== undefined && value !== "") {
            el.value = value;
        }
    }

    function selectOptionByText(selectId, keyword) {
        const select = document.getElementById(selectId);
        if (!select || !keyword) return false;
        const kw = keyword.toLowerCase();
        for (const opt of select.options) {
            if (opt.value && opt.text.toLowerCase().includes(kw)) {
                select.value = opt.value;
                return true;
            }
        }
        return false;
    }

    function showStatus(msg, cssClass) {
        if (!statusBox) return;
        statusBox.className = `small mt-1 fw-semibold ${cssClass}`;
        statusBox.textContent = msg;
    }

    btnLookup.addEventListener("click", lookupIsbn);

    // Nhấn Enter trong ô ISBN sẽ tra cứu thay vì submit form
    isbnInput.addEventListener("keydown", function (e) {
        if (e.key === "Enter") {
            e.preventDefault();
            lookupIsbn();
        }
    });
});