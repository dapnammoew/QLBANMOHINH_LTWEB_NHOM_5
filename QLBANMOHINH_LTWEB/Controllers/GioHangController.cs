using QLBANMOHINH_LTWEB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLBANMOHINH_LTWEB.Controllers
{
    public class GioHangController : Controller
    {
        QL_MOHINH db = new QL_MOHINH();

        // Lấy giỏ hàng từ Session
        public List<GioHang> Laygiohang()
        {
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang == null)
            {
               
                lstGiohang = new List<GioHang>();
                Session["GioHang"] = lstGiohang;
            }
            return lstGiohang;
        }

        // Thêm hàng vào giỏ
        public ActionResult ThemGioHang(int iMasp, string strURL)
        {
            
            List<GioHang> lstGiohang = Laygiohang();

            GioHang sanpham = lstGiohang.Find(n => n.iMasp == iMasp);

            if (sanpham == null) 
            {
                sanpham = new GioHang(iMasp);
                lstGiohang.Add(sanpham);
            }
            else 
            {
                sanpham.iSoluong++;
            }

           
            return RedirectToAction("Index", "GioHang");
        }

        // Tính tổng số lượng
        private int TongSoLuong()
        {
            int iTongSoLuong = 0;
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang != null)
            {
                iTongSoLuong = lstGiohang.Sum(n => n.iSoluong);
            }
            return iTongSoLuong;
        }

        // Tính tổng tiền
        private double TongTien()
        {
            double dTongTien = 0;
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang != null)
            {
                dTongTien = lstGiohang.Sum(n => n.dThanhtien);
            }
            return dTongTien;
        }

        // Trang Giỏ Hàng
        public ActionResult Index()
        {
            List<GioHang> lstGiohang = Laygiohang();
            if (lstGiohang.Count == 0)
            {
                return RedirectToAction("Index", "SanPham");
            }
            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return View(lstGiohang);
        }

        // Partial View cho Icon Giỏ hàng
        public ActionResult GioHangPartial()
        {
            ViewBag.Tongsoluong = TongSoLuong();
            ViewBag.Tongtien = TongTien();
            return PartialView();
        }

        // Xóa Sản Phẩm
        public ActionResult XoaGioHang(int iMaSP)
        {
            List<GioHang> lstGiohang = Laygiohang();
            GioHang sanpham = lstGiohang.SingleOrDefault(n => n.iMasp == iMaSP);
            if (sanpham != null)
            {
                lstGiohang.Remove(sanpham);
            }
            if (lstGiohang.Count == 0)
            {
                return RedirectToAction("Index", "SanPham");
            }
            return RedirectToAction("Index");
        }

        // Cập nhật số lượng từ trang Giỏ hàng
        [HttpPost]
        public ActionResult CapNhatGioHang(int iMaSP, FormCollection f)
        {
            List<GioHang> lstGiohang = Laygiohang();
            GioHang sanpham = lstGiohang.SingleOrDefault(n => n.iMasp == iMaSP);

            if (sanpham != null)
            {
                
                sanpham.iSoluong = int.Parse(f["txtSoLuong"].ToString());
            }
            return RedirectToAction("Index");
        }

        // Xóa 
        public ActionResult XoaTatCa()
        {
            List<GioHang> lstGiohang = Laygiohang();
            lstGiohang.Clear();
            return RedirectToAction("Index", "SanPham");
        }
    }
}