using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Data.Entity; 
using QLBANMOHINH_LTWEB.Models;

namespace QLBANMOHINH_LTWEB.Controllers
{
    public class HomeController : Controller
    {
        private QL_MOHINH db = new QL_MOHINH();

        public ActionResult Index()
        {

            var sanPhams = db.SANPHAMs
                             .Include(s => s.ANHSANPHAMs)
                             .OrderByDescending(s => s.MASP)
                             .Take(8)
                             .ToList();

            return View(sanPhams);
        }

        public ActionResult About()
        {
            ViewBag.Message = "Giới thiệu về cửa hàng.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Trang liên hệ.";
            return View();
        }
    }
}