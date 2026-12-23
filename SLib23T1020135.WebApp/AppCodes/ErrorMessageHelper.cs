using Microsoft.Data.SqlClient;
using System;

namespace SLib23T1020135.WebApp.AppCodes
{
    /// <summary>
    /// Chuyển đổi các ngoại lệ hệ thống (đặc biệt là lỗi SQL Server) sang thông báo tiếng Việt thân thiện.
    /// </summary>
    public static class ErrorMessageHelper
    {
        public static string ToVietnamese(Exception ex)
        {
            if (ex == null)
                return "Đã xảy ra lỗi không xác định.";

            // Unwrap AggregateException / InnerException để tìm SqlException
            Exception current = ex;
            if (current is AggregateException agg && agg.InnerException != null)
                current = agg.InnerException;

            var sqlEx = current as SqlException ?? current.InnerException as SqlException;
            if (sqlEx != null)
            {
                return TranslateSqlException(sqlEx);
            }

            // Dự phòng: nếu lỗi SQL bị bọc lại thành Exception thường nhưng vẫn giữ message tiếng Anh
            string rawMsg = current.Message ?? string.Empty;
            if (rawMsg.Contains("Cannot insert duplicate key", StringComparison.OrdinalIgnoreCase) ||
                rawMsg.Contains("Violation of UNIQUE KEY", StringComparison.OrdinalIgnoreCase) ||
                rawMsg.Contains("Violation of PRIMARY KEY", StringComparison.OrdinalIgnoreCase))
            {
                return TranslateDuplicateMessage(rawMsg);
            }
            if (rawMsg.Contains("REFERENCE constraint", StringComparison.OrdinalIgnoreCase))
            {
                return "Không thể xóa hoặc sửa dữ liệu này vì đang được sử dụng ở mục khác.";
            }

            // Các lỗi nghiệp vụ do tầng BusinessLayer chủ động throw (đã viết bằng tiếng Việt)
            if (current is ArgumentException argEx)
            {
                string msg = argEx.Message ?? "Dữ liệu không hợp lệ.";
                if (!string.IsNullOrEmpty(argEx.ParamName))
                {
                    msg = msg.Replace($" (Parameter '{argEx.ParamName}')", string.Empty)
                             .Replace($"{Environment.NewLine}Parameter name: {argEx.ParamName}", string.Empty);
                }
                return msg.Trim();
            }

            if (current is InvalidOperationException || current is KeyNotFoundException)
            {
                return current.Message ?? "Dữ liệu không hợp lệ.";
            }

            if (current is TimeoutException || current is TaskCanceledException)
            {
                return "Hệ thống xử lý quá thời gian cho phép. Vui lòng thử lại.";
            }

            if (current is FormatException)
            {
                return "Dữ liệu nhập vào không đúng định dạng. Vui lòng kiểm tra lại.";
            }

            return "Đã xảy ra lỗi hệ thống. Vui lòng thử lại sau.";
        }

        private static string TranslateDuplicateMessage(string msg)
        {
            if (msg.Contains("UX_LoanItems_ActiveCopy", StringComparison.OrdinalIgnoreCase))
                return "Bản sao sách này đang nằm trong một phiếu mượn chưa hoàn tất trả. Vui lòng kiểm tra lại.";
            if (msg.Contains("ISBN", StringComparison.OrdinalIgnoreCase))
                return "Mã ISBN này đã tồn tại trong hệ thống (bao gồm cả đầu sách đã ngừng sử dụng). Vui lòng kiểm tra lại.";
            if (msg.Contains("Barcode", StringComparison.OrdinalIgnoreCase))
                return "Mã vạch bản sao này đã tồn tại trong hệ thống. Vui lòng chọn mã khác.";
            if (msg.Contains("Email", StringComparison.OrdinalIgnoreCase))
                return "Địa chỉ email này đã được sử dụng trong hệ thống.";
            if (msg.Contains("Phone", StringComparison.OrdinalIgnoreCase))
                return "Số điện thoại này đã được sử dụng trong hệ thống.";
            if (msg.Contains("Code", StringComparison.OrdinalIgnoreCase))
                return "Mã định danh này đã tồn tại trong hệ thống. Vui lòng nhập mã khác.";
            return "Dữ liệu bị trùng lặp với bản ghi đã có trong hệ thống. Vui lòng kiểm tra lại.";
        }

        private static string TranslateSqlException(SqlException sqlEx)
        {
            string msg = sqlEx.Message ?? string.Empty;

            switch (sqlEx.Number)
            {
                // 2601: Cannot insert duplicate key row in object '...' with unique index '...'
                // 2627: Violation of UNIQUE KEY / PRIMARY KEY constraint '...'
                case 2601:
                case 2627:
                    return TranslateDuplicateMessage(msg);

                // 547: Foreign key / Reference / Check constraint violation
                case 547:
                    if (msg.Contains("DELETE", StringComparison.OrdinalIgnoreCase))
                        return "Không thể xóa dữ liệu này vì đang được sử dụng ở mục khác.";
                    if (msg.Contains("CHECK", StringComparison.OrdinalIgnoreCase))
                        return "Giá trị nhập vào không hợp lệ theo quy định dữ liệu.";
                    return "Dữ liệu liên kết không hợp lệ hoặc không tồn tại.";

                // 515: Cannot insert the value NULL into column '...'
                case 515:
                    return "Thiếu thông tin bắt buộc. Vui lòng nhập đầy đủ các trường cần thiết.";

                // 2628 / 8152: String or binary data would be truncated
                case 2628:
                case 8152:
                    return "Dữ liệu nhập vào quá dài so với độ dài cho phép.";

                // -2: Timeout expired
                case -2:
                    return "Hệ thống cơ sở dữ liệu phản hồi quá chậm. Vui lòng thử lại.";

                // Lỗi kết nối / đăng nhập SQL Server
                case 2:
                case 40:
                case 53:
                case 4060:
                case 18456:
                    return "Không thể kết nối tới cơ sở dữ liệu. Vui lòng kiểm tra lại kết nối hoặc thử lại sau.";

                default:
                    return "Lỗi lưu trữ dữ liệu. Vui lòng kiểm tra lại thông tin đã nhập.";
            }
        }
    }
}
