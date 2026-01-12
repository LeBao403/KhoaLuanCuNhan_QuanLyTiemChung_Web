using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLTiemChung_Web.Areas.Staff.Controllers
{
    [Authorize]
    public class BaseStaffController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            var session = filterContext.HttpContext.Session;

            // 1. Kiểm tra Đăng nhập VÀ là Nhân viên
            if (session["UserType"] == null || session["UserType"].ToString() != "Employee")
            {
                filterContext.Result = new RedirectToRouteResult(
                    new System.Web.Routing.RouteValueDictionary(new
                    {
                        controller = "Account",
                        action = "Login",
                        area = ""
                    })
                );
                return; // Dừng thực thi
            }

            // 2. Kiểm tra có Mã Chức Vụ không (Quan trọng)
            if (session["MaChucVu"] == null || (int)session["MaChucVu"] == 0)
            {
                filterContext.Result = new RedirectToRouteResult(
                   new System.Web.Routing.RouteValueDictionary(new
                   {
                       controller = "Account",
                       action = "Login",
                       area = "",
                       message = "Tài khoản nhân viên chưa được phân quyền."
                   })
               );
                return; // Dừng thực thi
            }

            // 3. Kiểm tra có Mã Cơ Sơ không (Bắt buộc cho Staff)
            if (session["MaCoSo"] == null || (int)session["MaCoSo"] == 0)
            {
                filterContext.Result = new RedirectToRouteResult(
                   new System.Web.Routing.RouteValueDictionary(new
                   {
                       controller = "Account",
                       action = "Login",
                       area = "",
                       message = "Tài khoản nhân viên chưa được gán Cơ sở."
                   })
               );
                return; // Dừng thực thi
            }

            base.OnActionExecuting(filterContext);
        }
    }
}