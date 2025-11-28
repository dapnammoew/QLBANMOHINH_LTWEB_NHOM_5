using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLBANMOHINH_LTWEB.Models;

namespace QLBANMOHINH_LTWEB.Areas.Admin.Controllers
{
    
    public class DonHangController : BaseController
    {
        private QL_MOHINH db = new QL_MOHINH();

        // DANH SÁCH ĐƠN HÀNG
        public ActionResult Index()
        {
           
            var donHangs = db.DONHANGs
                             .Include("KHACHHANG")
                             .Include("NHANVIEN")
                             .OrderByDescending(d => d.NGAYDAT);
            return View(donHangs.ToList());
        }

        // XEM CHI TIẾT ĐƠN HÀNG
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            DONHANG donHang = db.DONHANGs.Find(id);
            if (donHang == null) return HttpNotFound();

          
            return View(donHang);
        }

        // CẬP NHẬT ĐƠN HÀNG (Gán nhân viên, sửa ngày...)
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            DONHANG donHang = db.DONHANGs.Find(id);
            if (donHang == null) return HttpNotFound();


            ViewBag.MAKH = new SelectList(db.KHACHHANGs, "MAKH", "TENKH", donHang.MAKH);
            ViewBag.MANV = new SelectList(db.NHANVIENs, "MANV", "TENNV", donHang.MANV);

            return View(donHang);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(DONHANG donHang)
        {
            if (ModelState.IsValid)
            {
                db.Entry(donHang).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            ViewBag.MAKH = new SelectList(db.KHACHHANGs, "MAKH", "TENKH", donHang.MAKH);
            ViewBag.MANV = new SelectList(db.NHANVIENs, "MANV", "TENNV", donHang.MANV);
            return View(donHang);
        }

        // XÓA ĐƠN HÀNG
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            DONHANG donHang = db.DONHANGs.Find(id);
            if (donHang == null) return HttpNotFound();

            return View(donHang);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            DONHANG donHang = db.DONHANGs.Find(id);

            // Xóa chi tiết đơn hàng trước (Khóa ngoại)
            var chiTiet = db.CHITIET_DONHANG.Where(c => c.MADH == id).ToList();
            foreach (var item in chiTiet)
            {
                db.CHITIET_DONHANG.Remove(item);
            }

            // Xóa đơn hàng
            db.DONHANGs.Remove(donHang);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing) db.Dispose();
            base.Dispose(disposing);
        }
    }
}