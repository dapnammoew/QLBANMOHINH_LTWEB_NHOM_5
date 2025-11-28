using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using QLBANMOHINH_LTWEB.Models;

namespace QLBANMOHINH_LTWEB.Controllers
{
    public class DatHangController : Controller
    {
        QL_MOHINH db = new QL_MOHINH();

   
        // Trang Xác Nhận Thanh Toán
        // GET
       
        [HttpGet]
        public ActionResult Index()
        {
            // Kiểm tra đăng nhập
            if (Session["UserID"] == null || Session["UserID"].ToString() == "")
            {
                //Quay lại trang đặt hàng
                return RedirectToAction("DangNhap", "Account", new { returnUrl = Url.Action("Index", "DatHang") });
            }

            // Kiểm tra giỏ hàng
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang == null || lstGiohang.Count == 0)
            {
                return RedirectToAction("Index", "SanPham");
            }

            // Lấy thông tin người dùng
            int userID = int.Parse(Session["UserID"].ToString());
            var user = db.NGUOIDUNGs.SingleOrDefault(u => u.USERID == userID);

            // tổng tiền
            ViewBag.TongTien = lstGiohang.Sum(n => n.dThanhtien);

            return View(user);
        }

        
        // Xử lý Đặt Hàng 
        // POST
      
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DatHang(FormCollection f)
        {
            // Lấy giỏ hàng
            List<GioHang> lstGiohang = Session["GioHang"] as List<GioHang>;
            if (lstGiohang == null || lstGiohang.Count == 0) return RedirectToAction("Index", "SanPham");

            // Lấy UserID hiện tại
            if (Session["UserID"] == null) return RedirectToAction("DangNhap", "Account");
            int userID = int.Parse(Session["UserID"].ToString());

            // Lấy thông tin User
            var user = db.NGUOIDUNGs.SingleOrDefault(u => u.USERID == userID);

           
            // 1. Kiểm tra xem User
            var khachHang = db.KHACHHANGs.FirstOrDefault(k => k.EMAIL == user.EMAIL);

            if (khachHang == null)
            {
                // Nếu chưa có -> Tạo mới Khách hàng
                khachHang = new KHACHHANG();
                khachHang.TENKH = user.HOTEN;      
                khachHang.EMAIL = user.EMAIL;      
                khachHang.SDT = f["SDTNhan"];      
                khachHang.DIACHI = f["DiaChiNhan"];

                db.KHACHHANGs.Add(khachHang);
                db.SaveChanges();
            }
            else
            {
                // Nếu đã có -> Cập nhật lại địa chỉ/SĐT mới nhất khách vừa nhập
                khachHang.TENKH = user.HOTEN;
                khachHang.SDT = f["SDTNhan"];
                khachHang.DIACHI = f["DiaChiNhan"];
                db.SaveChanges();
            }

            // TẠO ĐƠN HÀNG 
            DONHANG ddh = new DONHANG();
            ddh.MAKH = khachHang.MAKH; 
            ddh.NGAYDAT = DateTime.Now;
            ddh.TONGTIEN = (decimal)lstGiohang.Sum(n => n.dThanhtien);



            db.DONHANGs.Add(ddh);
            db.SaveChanges(); 

            // TẠO CHI TIẾT ĐƠN HÀNG
            foreach (var item in lstGiohang)
            {
                CHITIET_DONHANG ctdh = new CHITIET_DONHANG();
                ctdh.MADH = ddh.MADH;
                ctdh.MASP = item.iMasp;
                ctdh.SOLUONG = item.iSoluong;
                ctdh.DONGIA = (decimal)item.dDongia;
                db.CHITIET_DONHANG.Add(ctdh);

                // Cập nhật tồn kho
                var sp = db.SANPHAMs.SingleOrDefault(s => s.MASP == item.iMasp);
                if (sp != null && sp.SOLUONGTON >= item.iSoluong)
                {
                    sp.SOLUONGTON -= item.iSoluong;
                }
            }

            db.SaveChanges();

            // 4. XÓA GIỎ HÀNG & CHUYỂN HƯỚNG
            Session["GioHang"] = null;

            return RedirectToAction("HoanThanh");
        }

        
        // Trang Thông Báo Thành Công
        public ActionResult HoanThanh()
        {
            return View();
        }
    }
}