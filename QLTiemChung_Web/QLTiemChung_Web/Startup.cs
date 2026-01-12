using Hangfire;
using Owin;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLTiemChung_Web
{
    public class Startup
    {
        public void Configuration(IAppBuilder app)
        {
            string connectionString = System.Configuration.ConfigurationManager.ConnectionStrings["dbcs"].ConnectionString;

            // Cấu hình Hangfire dùng SQL Server
            GlobalConfiguration.Configuration.UseSqlServerStorage(connectionString);

            // (Quan trọng) Khởi động Hangfire Server
            // Dòng này sẽ đảm bảo web của bạn "thức" 24/7
            app.UseHangfireServer();

            // Bạn có thể xem lịch sử các Job đã chạy tại /hangfire
            app.UseHangfireDashboard("/hangfire");
        }
    }
}