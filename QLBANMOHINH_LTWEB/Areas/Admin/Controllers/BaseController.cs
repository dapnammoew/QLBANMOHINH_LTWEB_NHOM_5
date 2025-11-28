using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLBANMOHINH_LTWEB.Areas.Admin.Controllers
{
    
    public class BaseController : Controller
    {
       
        protected override void OnActionExecuting(ActionExecutingContext filterContext)
        {
           
            if (Session["UserID"] == null || Session["VaiTro"].ToString() != "ADMIN")
            {
                
                filterContext.Result = RedirectToAction("DangNhap", "Account", new { area = "" });
            }

            base.OnActionExecuting(filterContext);
        }
    }
}