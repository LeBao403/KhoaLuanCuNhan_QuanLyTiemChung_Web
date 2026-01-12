using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace QLTiemChung_Web.Controllers
{
    public class BaseCustomerController : Controller
    {
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
            // Kiểm tra Session MaKH (Mã Khách Hàng)
            if (Session["MaKH"] == null)
            {
                // Nếu chưa đăng nhập, đá về trang Login
                filterContext.Result = new RedirectToRouteResult(
                    new RouteValueDictionary(new
                    {
                        controller = "Account", // Tên Controller Đăng nhập của bạn
                        action = "Login",
                        Area = "" // Đảm bảo nó ở Area gốc
                    }));
            }
            base.OnActionExecuting(filterContext);
        }
    }
}