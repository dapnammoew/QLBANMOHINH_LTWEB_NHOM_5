using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLBANMOHINH_LTWEB.Models;

namespace QLBANMOHINH_LTWEB.Areas.Admin.Controllers
{
    
    public class ThongKeController : BaseController
    {
        private QL_MOHINH db = new QL_MOHINH();

        public ActionResult Index()
        {
           
            decimal tongDoanhThu = db.DONHANGs.Sum(n => n.TONGTIEN) ?? 0;
            int tongDonHang = db.DONHANGs.Count();
            int tongThanhVien = db.NGUOIDUNGs.Count();
            int tongSanPham = db.SANPHAMs.Count();

            ViewBag.TongDoanhThu = tongDoanhThu;
            ViewBag.TongDonHang = tongDonHang;
            ViewBag.TongThanhVien = tongThanhVien;
            ViewBag.TongSanPham = tongSanPham;

            // 2. Vẽ biểu đồ Doanh thu theo tháng 
            var namHienTai = DateTime.Now.Year;

           
            var dataThongKe = db.DONHANGs
                .Where(n => n.NGAYDAT.Value.Year == namHienTai)
                .GroupBy(n => n.NGAYDAT.Value.Month)
                .Select(g => new
                {
                    Thang = g.Key,
                    TongTien = g.Sum(x => x.TONGTIEN)
                })
                .OrderBy(x => x.Thang)
                .ToList();

            
            List<decimal> lstDoanhThu = new List<decimal>(new decimal[12]);
            List<string> lstThang = new List<string> { "Thg 1", "Thg 2", "Thg 3", "Thg 4", "Thg 5", "Thg 6", "Thg 7", "Thg 8", "Thg 9", "Thg 10", "Thg 11", "Thg 12" };

            // Gán dữ liệu thực tế
            foreach (var item in dataThongKe)
            {
                
                lstDoanhThu[item.Thang - 1] = item.TongTien ?? 0;
            }

            // Đưa dữ liệu vào View
            ViewBag.Labels = lstThang;
            ViewBag.DataRevenue = lstDoanhThu;
            ViewBag.Nam = namHienTai;

            return View();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}