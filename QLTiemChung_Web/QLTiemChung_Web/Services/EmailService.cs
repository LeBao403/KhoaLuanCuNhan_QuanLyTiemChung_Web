using QLTiemChung_Web.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Text;
using System.Threading.Tasks;
using System.Web;
using System.IO;

namespace QLTiemChung_Web.Services
{
    public class EmailService
    {
        public void SendPaymentConfirmation(EmailXacNhanDangKyViewModel data, byte[] pdfData = null, string pdfName = "HoaDon.pdf")
        {
            if (string.IsNullOrEmpty(data?.EmailNguoiDangKy)) return;

            try
            {
                SmtpClient client = new SmtpClient();
                MailMessage msg = new MailMessage
                {
                    From = new MailAddress(client.Credentials.GetCredential(client.Host, client.Port, "Basic").UserName),
                    Subject = $"[VNVC] Hóa đơn điện tử & Xác nhận thanh toán - Phiếu #{data.MaPhieuDK}",
                    IsBodyHtml = true,
                    Body = BuildEmailBody_Registration(data)
                };
                msg.To.Add(new MailAddress(data.EmailNguoiDangKy));

                // --- LOGIC ĐÍNH KÈM FILE PDF (MỚI) ---
                if (pdfData != null && pdfData.Length > 0)
                {
                    // Chuyển mảng byte thành luồng dữ liệu (Stream)
                    MemoryStream ms = new MemoryStream(pdfData);

                    // Tạo đối tượng Attachment
                    // "application/pdf" là định dạng file để email nhận diện đúng là PDF
                    Attachment attachment = new Attachment(ms, pdfName, "application/pdf");

                    // Thêm vào email
                    msg.Attachments.Add(attachment);
                }
                // --------------------------------------

                // Gửi nền
                // Lưu ý: MemoryStream sẽ được Garbage Collector dọn dẹp sau khi gửi xong
                Task.Run(() => client.Send(msg));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi gửi Email Thanh toán: " + ex.Message);
            }
        }


        // =========================================================================
        // HÀM 1: GỬI XÁC NHẬN ĐĂNG KÝ (GỌI SAU KHI TẠO PHIẾU ĐK THÀNH CÔNG)
        // =========================================================================
        public void SendRegistrationConfirmation(EmailXacNhanDangKyViewModel data)
        {
            if (string.IsNullOrEmpty(data?.EmailNguoiDangKy)) return;

            try
            {
                SmtpClient client = new SmtpClient();
                MailMessage msg = new MailMessage
                {
                    From = new MailAddress(client.Credentials.GetCredential(client.Host, client.Port, "Basic").UserName),
                    Subject = $"[VNVC] Xác nhận Phiếu đăng ký lịch tiêm chủng #{data.MaPhieuDK}",
                    IsBodyHtml = true,
                    Body = BuildEmailBody_Registration(data) // Gọi Helper 1
                };
                msg.To.Add(new MailAddress(data.EmailNguoiDangKy));

                // Gửi nền
                Task.Run(() => client.Send(msg));
            }
            catch (Exception ex)
            {
                // Ghi lại lỗi (Quan trọng: Không 'throw' để không làm sập luồng chính)
                System.Diagnostics.Debug.WriteLine("Lỗi gửi Email Đăng Ký: " + ex.Message);
            }
        }

        // =========================================================================
        // HÀM 2: GỬI NHẮC LỊCH HẸN (GỌI BẰNG 1 HÀM TỰ ĐỘNG HÀNG NGÀY)
        // =========================================================================
        public void SendReminderEmail(EmailLichHenViewModel data)
        {
            if (string.IsNullOrEmpty(data?.EmailKhachHang)) return;

            try
            {
                SmtpClient client = new SmtpClient();
                MailMessage msg = new MailMessage
                {
                    From = new MailAddress(client.Credentials.GetCredential(client.Host, client.Port, "Basic").UserName),
                    Subject = $"[VNVC] LỊCH HẸN SẮP TỚI: Tiêm chủng tại {data.TenCoSo} vào ngày {data.NgayHen:dd/MM/yyyy}",
                    IsBodyHtml = true,
                    Body = BuildEmailBody_Reminder(data) // Gọi Helper 2
                };
                msg.To.Add(new MailAddress(data.EmailKhachHang));

                Task.Run(() => client.Send(msg));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi gửi Email Nhắc Lịch: " + ex.Message);
            }
        }
        public void SendCompletionEmail(EmailTiemChungViewModel emailData)
        {
            try
            {
                // Cấu hình SmtpClient (nó sẽ tự động đọc từ Web.config)
                SmtpClient client = new SmtpClient();

                // Tạo nội dung Email
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(client.Credentials.GetCredential(client.Host, client.Port, "Basic").UserName); // Lấy email "from" từ config
                msg.To.Add(new MailAddress(emailData.EmailKhachHang));
                msg.Subject = $"[VNVC] Xác nhận hoàn thành mũi tiêm: {emailData.TenVaccine}";
                msg.IsBodyHtml = true;

                // Tạo nội dung HTML
                msg.Body = BuildEmailBody_Completion(emailData);

                // Gửi email (nên dùng Task.Run để chạy nền, không làm chậm Controller)
                Task.Run(() => client.Send(msg));
            }
            catch (System.Exception ex)
            {
                // Có thể log lỗi ở đây
                // (Quan trọng) Bỏ qua lỗi để không làm sập luồng chính
            }
        }

        // Link logo VNVC (Dùng chung)
        private const string LOGO_URL = "https://vnvc.vn/wp-content/uploads/2024/05/vnvc-logo.png";

        // --- 1. TEMPLATE XÁC NHẬN ĐĂNG KÝ / THANH TOÁN ---
        private string BuildEmailBody_Registration(EmailXacNhanDangKyViewModel data)
        {
            var sb = new StringBuilder();
            sb.Append("<html><body style='font-family: Arial, sans-serif; line-height: 1.6; background-color: #f4f6f8; padding: 20px;'>");

            // Container
            sb.Append("<div style='max-width: 650px; margin: 0 auto; background: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 2px 8px rgba(0,0,0,0.05); border: 1px solid #e1e4e8;'>");

            // Header (Logo + Title)
            sb.Append("<div style='background-color: #0056b3; padding: 30px; text-align: center;'>");
            sb.Append($"<img src='{LOGO_URL}' alt='VNVC' style='max-width: 150px; margin-bottom: 15px;' />");
            sb.Append("<h2 style='color: #ffffff; margin: 0; font-size: 22px; text-transform: uppercase;'>Xác Nhận Đăng Ký & Thanh Toán</h2>");
            sb.Append("</div>");

            // Body Content
            sb.Append("<div style='padding: 30px;'>");
            sb.Append($"<p style='font-size: 16px;'>Chào <strong>{data.TenNguoiDangKy}</strong>,</p>");
            sb.Append($"<p>Cảm ơn quý khách đã tin tưởng VNVC. Chúng tôi đã ghi nhận phiếu đăng ký <strong>#{data.MaPhieuDK}</strong> vào ngày {data.NgayDangKy:dd/MM/yyyy}.</p>");

            // Box Tổng tiền
            sb.Append("<div style='background-color: #f8f9fa; padding: 15px; border-left: 4px solid #28a745; margin: 20px 0; border-radius: 4px;'>");
            sb.Append($"<p style='margin: 0; font-size: 15px; color: #28a745; font-weight: bold;'>TRẠNG THÁI THANH TOÁN: {data.TongTienDaThanhToan:N0} VNĐ</p>");
            sb.Append("</div>");

            sb.Append("<h3 style='color: #0056b3; border-bottom: 2px solid #eee; padding-bottom: 10px; margin-top: 30px;'>CHI TIẾT LỊCH HẸN</h3>");

            // List người tiêm
            foreach (var lichHen in data.LichHenList)
            {
                sb.Append("<div style='background: #fff; border: 1px solid #e1e4e8; border-radius: 8px; padding: 20px; margin-bottom: 15px;'>");

                sb.Append($"<h4 style='margin: 0 0 10px 0; color: #333;'>👤 Người tiêm: {lichHen.TenKhachHang}</h4>");

                sb.Append("<table style='width: 100%; border-collapse: collapse;'>");
                sb.Append($"<tr><td style='padding: 5px 0; color: #666; width: 100px;'>Ngày hẹn:</td><td><strong>{lichHen.NgayHen:dd/MM/yyyy}</strong></td></tr>");
                sb.Append($"<tr><td style='padding: 5px 0; color: #666;'>Tại:</td><td>{lichHen.TenCoSo}</td></tr>");
                sb.Append($"<tr><td style='padding: 5px 0; color: #666; vertical-align: top;'>Vắc xin:</td><td>");

                foreach (var v in lichHen.VaccineList)
                {
                    sb.Append($"<span style='display: inline-block; background: #e7f1ff; color: #0056b3; padding: 2px 8px; border-radius: 12px; font-size: 13px; margin-right: 5px; margin-bottom: 5px;'>{v}</span>");
                }

                sb.Append("</td></tr></table>");
                sb.Append("</div>");
            }

            sb.Append("<p style='margin-top: 30px; font-size: 14px; color: #666;'>Vui lòng mang theo mã phiếu này khi đến trung tâm để check-in nhanh chóng.</p>");

            sb.Append("</div>"); // End Body Content

            // Footer
            sb.Append("<div style='background-color: #f4f6f8; padding: 20px; text-align: center; font-size: 12px; color: #888; border-top: 1px solid #e1e4e8;'>");
            sb.Append("<p style='margin: 0;'>Hệ thống Tiêm chủng VNVC<br>Hotline: 028 7300 6595 | Website: vnvc.vn</p>");
            sb.Append("</div>");

            sb.Append("</div></body></html>");
            return sb.ToString();
        }

        // --- 2. TEMPLATE NHẮC LỊCH HẸN (QUAN TRỌNG) ---
        private string BuildEmailBody_Reminder(EmailLichHenViewModel data)
        {
            var sb = new StringBuilder();
            sb.Append("<html><body style='font-family: Arial, sans-serif; line-height: 1.6; background-color: #fff5f2; padding: 20px;'>");

            sb.Append("<div style='max-width: 600px; margin: 0 auto; background: #ffffff; border-radius: 8px; overflow: hidden; box-shadow: 0 4px 15px rgba(255, 107, 53, 0.15); border: 1px solid #ffd8cc;'>");

            // Header (Màu cam nhắc nhở)
            sb.Append("<div style='background-color: #ff6b35; padding: 25px; text-align: center;'>");
            sb.Append($"<img src='{LOGO_URL}' alt='VNVC' style='max-width: 130px; margin-bottom: 10px; filter: brightness(0) invert(1);' />"); // Logo trắng
            sb.Append("<h2 style='color: #ffffff; margin: 0; font-size: 20px;'>NHẮC LỊCH HẸN SẮP TỚI</h2>");
            sb.Append("</div>");

            sb.Append("<div style='padding: 30px;'>");
            sb.Append($"<p style='font-size: 16px;'>Kính gửi quý khách <strong>{data.TenKhachHang}</strong>,</p>");
            sb.Append("<p>VNVC xin trân trọng nhắc quý khách về lịch hẹn tiêm chủng quan trọng sắp tới:</p>");

            // Box Thời gian & Địa điểm
            sb.Append("<div style='background-color: #fff0eb; padding: 20px; border-radius: 8px; margin: 20px 0; text-align: center;'>");
            sb.Append($"<div style='font-size: 14px; color: #ff6b35; font-weight: bold; text-transform: uppercase; margin-bottom: 5px;'>THỜI GIAN</div>");
            sb.Append($"<div style='font-size: 24px; font-weight: bold; color: #333; margin-bottom: 15px;'>{data.NgayHen:dd/MM/yyyy}</div>");
            sb.Append($"<div style='font-size: 14px; color: #666;'>Tại: <strong>{data.TenCoSo}</strong></div>");
            sb.Append($"<div style='font-size: 13px; color: #888;'>{data.DiaChiCoSo}</div>");
            sb.Append("</div>");

            sb.Append("<p style='font-weight: bold; margin-bottom: 10px;'>Vắc xin dự kiến:</p>");
            sb.Append("<ul style='list-style-type: none; padding: 0;'>");
            foreach (var v in data.VaccineList)
            {
                sb.Append($"<li style='background: #f8f9fa; border: 1px solid #eee; padding: 10px 15px; margin-bottom: 5px; border-radius: 4px; color: #333;'>💉 {v}</li>");
            }
            sb.Append("</ul>");

            sb.Append("<hr style='border: 0; border-top: 1px dashed #ddd; margin: 25px 0;'>");
            sb.Append("<p style='font-size: 14px; color: #666;'>Quý khách vui lòng mang theo sổ tiêm chủng (nếu có) và đến đúng giờ để đảm bảo quy trình khám sàng lọc.</p>");
            sb.Append("<p style='font-size: 13px; color: #999; font-style: italic;'>Nếu cần thay đổi lịch hẹn, vui lòng liên hệ hotline.</p>");
            sb.Append("</div>");

            // Footer
            sb.Append("<div style='background-color: #fafafa; padding: 15px; text-align: center; font-size: 11px; color: #aaa; border-top: 1px solid #eee;'>");
            sb.Append("VNVC - Hệ thống tiêm chủng hàng đầu Việt Nam");
            sb.Append("</div>");

            sb.Append("</div></body></html>");
            return sb.ToString();
        }

        // --- 3. TEMPLATE HOÀN THÀNH MŨI TIÊM ---
        private string BuildEmailBody_Completion(EmailTiemChungViewModel data)
        {
            var sb = new StringBuilder();
            sb.Append("<html><body style='font-family: Arial, sans-serif; line-height: 1.6; background-color: #f0f7ff; padding: 20px;'>");

            sb.Append("<div style='max-width: 600px; margin: 0 auto; background: #ffffff; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 20px rgba(0, 86, 179, 0.1); border: 1px solid #cce5ff;'>");

            // Header
            sb.Append("<div style='background: linear-gradient(135deg, #0056b3, #007bff); padding: 30px; text-align: center;'>");
            sb.Append($"<img src='{LOGO_URL}' alt='VNVC' style='max-width: 140px; margin-bottom: 15px; filter: brightness(0) invert(1);' />");
            sb.Append("<h2 style='color: #ffffff; margin: 0; font-size: 20px;'>XÁC NHẬN HOÀN THÀNH MŨI TIÊM</h2>");
            sb.Append("</div>");

            sb.Append("<div style='padding: 30px;'>");
            sb.Append($"<p>Kính gửi quý khách <strong>{data.TenKhachHang}</strong>,</p>");
            sb.Append("<p>Chúc mừng quý khách đã hoàn thành mũi tiêm chủng an toàn tại VNVC.</p>");

            // Info Table
            sb.Append("<table style='width: 100%; border-collapse: separate; border-spacing: 0; border: 1px solid #e1e4e8; border-radius: 8px; overflow: hidden; margin: 20px 0;'>");

            sb.Append("<tr><td style='padding: 12px 15px; background: #f8f9fa; border-bottom: 1px solid #e1e4e8; color: #666; width: 40%;'>Vắc xin</td>");
            sb.Append($"<td style='padding: 12px 15px; border-bottom: 1px solid #e1e4e8; font-weight: bold; color: #0056b3;'>{data.TenVaccine}</td></tr>");

            //sb.Append("<tr><td style='padding: 12px 15px; background: #f8f9fa; border-bottom: 1px solid #e1e4e8; color: #666;'>Số lô</td>");
            //sb.Append($"<td style='padding: 12px 15px; border-bottom: 1px solid #e1e4e8;'>{data.MaLo}</td></tr>");

            sb.Append("<tr><td style='padding: 12px 15px; background: #f8f9fa; border-bottom: 1px solid #e1e4e8; color: #666;'>Ngày tiêm</td>");
            sb.Append($"<td style='padding: 12px 15px; border-bottom: 1px solid #e1e4e8;'>{data.NgayTiem:dd/MM/yyyy}</td></tr>");

            sb.Append("<tr><td style='padding: 12px 15px; background: #f8f9fa; border-bottom: 1px solid #e1e4e8; color: #666;'>Tại cơ sở</td>");
            sb.Append($"<td style='padding: 12px 15px; border-bottom: 1px solid #e1e4e8;'>{data.TenCoSoTiem}</td></tr>");

            sb.Append("<tr><td style='padding: 12px 15px; background: #f8f9fa; color: #666;'>Theo dõi 30p</td>");
            sb.Append($"<td style='padding: 12px 15px; color: #28a745; font-weight: bold;'>{data.TinhTrangSauTiem}</td></tr>");
            sb.Append("</table>");

            if (!string.IsNullOrEmpty(data.GhiChu))
            {
                sb.Append($"<div style='background: #fff3cd; padding: 15px; border-radius: 4px; font-size: 14px; color: #856404;'><strong>Ghi chú bác sĩ:</strong> {data.GhiChu}</div>");
            }

            sb.Append("<p style='margin-top: 25px;'>Cảm ơn quý khách đã tin tưởng dịch vụ.</p>");
            sb.Append("</div>");

            // Footer
            sb.Append("<div style='background-color: #f0f2f5; padding: 15px; text-align: center; font-size: 12px; color: #999;'>");
            sb.Append("&copy; 2025 Trung tâm Tiêm chủng VNVC");
            sb.Append("</div>");

            sb.Append("</div></body></html>");
            return sb.ToString();
        }


        // (Đảm bảo bạn đã khai báo hằng số này trong class)
        // private const string LOGO_URL = "https://vnvc.vn/wp-content/uploads/2024/05/vnvc-logo.png";

        // 1. Hàm Gửi Email Reset Password
        public void SendPasswordResetEmail(string toEmail, string username, string newPassword)
        {
            try
            {
                SmtpClient client = new SmtpClient();
                MailMessage msg = new MailMessage();
                msg.From = new MailAddress(client.Credentials.GetCredential(client.Host, client.Port, "Basic").UserName);
                msg.To.Add(new MailAddress(toEmail));

                // Tiêu đề email
                msg.Subject = "[VNVC] Thông báo cấp lại mật khẩu mới";
                msg.IsBodyHtml = true;

                // Gọi hàm dựng HTML đẹp
                msg.Body = BuildEmailBody_ResetPassword(username, newPassword);

                // Gửi bất đồng bộ
                Task.Run(() => client.Send(msg));
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine("Lỗi gửi email reset pass: " + ex.Message);
            }
        }

        // 2. Template HTML (Style giống Hóa đơn/Hoàn thành tiêm)
        private string BuildEmailBody_ResetPassword(string username, string newPassword)
        {
            var sb = new StringBuilder();
            sb.Append("<html><body style='font-family: Arial, sans-serif; line-height: 1.6; background-color: #f4f6f8; padding: 20px;'>");

            // Container chính (Bo góc, đổ bóng)
            sb.Append("<div style='max-width: 500px; margin: 0 auto; background: #ffffff; border-radius: 12px; overflow: hidden; box-shadow: 0 4px 20px rgba(0, 86, 179, 0.15); border: 1px solid #e1e4e8;'>");

            // Header (Gradient Xanh)
            sb.Append("<div style='background: linear-gradient(135deg, #0056b3, #007bff); padding: 30px; text-align: center;'>");
            sb.Append($"<img src='{LOGO_URL}' alt='VNVC' style='max-width: 130px; margin-bottom: 15px; filter: brightness(0) invert(1);' />");
            sb.Append("<h2 style='color: #ffffff; margin: 0; font-size: 22px; text-transform: uppercase;'>Cấp Lại Mật Khẩu</h2>");
            sb.Append("</div>");

            // Body
            sb.Append("<div style='padding: 30px; text-align: center;'>");
            sb.Append($"<p style='font-size: 16px; color: #333;'>Xin chào <strong>{username}</strong>,</p>");
            sb.Append("<p style='color: #555;'>Hệ thống đã nhận được yêu cầu khôi phục mật khẩu cho tài khoản của bạn. Dưới đây là mật khẩu mới được sinh ngẫu nhiên:</p>");

            // Box Mật khẩu (Nổi bật)
            sb.Append("<div style='background-color: #e7f1ff; border: 2px dashed #0056b3; border-radius: 8px; padding: 15px; margin: 25px 0;'>");
            sb.Append("<p style='margin: 0; font-size: 12px; text-transform: uppercase; color: #0056b3; font-weight: bold; letter-spacing: 1px;'>MẬT KHẨU MỚI</p>");
            sb.Append($"<h1 style='margin: 10px 0 0 0; color: #d9534f; font-size: 32px; letter-spacing: 3px; font-family: monospace;'>{newPassword}</h1>");
            sb.Append("</div>");

            // Lời nhắc nhở
            sb.Append("<p style='color: #555; font-size: 14px;'>Vì lý do bảo mật, vui lòng <strong>đăng nhập và đổi lại mật khẩu ngay</strong> sau khi truy cập được vào hệ thống.</p>");

            // Nút đăng nhập (Call to Action)
            sb.Append("<div style='margin-top: 25px;'>");
            // Lưu ý: Bạn có thể thay '#' bằng link login thật của web bạn (ví dụ: https://vnvc-web.com/Account/Login)
            sb.Append("<a href='#' style='background-color: #0056b3; color: white; padding: 12px 25px; text-decoration: none; border-radius: 50px; font-weight: bold; font-size: 14px;'>Đăng Nhập Ngay</a>");
            sb.Append("</div>");

            sb.Append("</div>"); // End Body

            // Footer
            sb.Append("<div style='background-color: #f8f9fa; padding: 15px; text-align: center; font-size: 12px; color: #999; border-top: 1px solid #eee;'>");
            sb.Append("Email này được gửi tự động. Vui lòng không trả lời.<br>&copy; 2025 Trung tâm Tiêm chủng VNVC");
            sb.Append("</div>");

            sb.Append("</div></body></html>");
            return sb.ToString();
        }
    }
}