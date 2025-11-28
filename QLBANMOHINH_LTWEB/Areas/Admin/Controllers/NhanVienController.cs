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
    public class NhanVienController : BaseController
    {
        private QL_MOHINH db = new QL_MOHINH();

        // DANH SÁCH
        public ActionResult Index()
        {
            return View(db.NHANVIENs.ToList());
        }

        // CHI TIẾT
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            NHANVIEN nHANVIEN = db.NHANVIENs.Find(id);
            if (nHANVIEN == null) return HttpNotFound();
            return View(nHANVIEN);
        }

        // TẠO MỚI
        public ActionResult Create()
        {
            return View();
        }

        // TẠO MỚI
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "MANV,TENNV,SDT")] NHANVIEN nHANVIEN)
        {
            if (ModelState.IsValid)
            {
                db.NHANVIENs.Add(nHANVIEN);
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(nHANVIEN);
        }

        // CHỈNH SỬA
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            NHANVIEN nHANVIEN = db.NHANVIENs.Find(id);
            if (nHANVIEN == null) return HttpNotFound();
            return View(nHANVIEN);
        }

        // CHỈNH SỬA
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "MANV,TENNV,SDT")] NHANVIEN nHANVIEN)
        {
            if (ModelState.IsValid)
            {
                db.Entry(nHANVIEN).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(nHANVIEN);
        }

        // XÓA 
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            NHANVIEN nHANVIEN = db.NHANVIENs.Find(id);
            if (nHANVIEN == null) return HttpNotFound();

           
            if (nHANVIEN.DONHANGs.Count > 0 || nHANVIEN.NHAPKHOes.Count > 0)
            {
                ViewBag.CanDelete = false;
                ViewBag.Error = "Nhân viên này đã có dữ liệu liên quan (Đơn hàng hoặc Nhập kho), không thể xóa!";
            }
            else
            {
                ViewBag.CanDelete = true;
            }
            return View(nHANVIEN);
        }

        // XÓA
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            NHANVIEN nHANVIEN = db.NHANVIENs.Find(id);

            
            if (nHANVIEN.DONHANGs.Count > 0 || nHANVIEN.NHAPKHOes.Count > 0)
            {
                ViewBag.CanDelete = false;
                ViewBag.Error = "Không thể xóa nhân viên này!";
                return View(nHANVIEN);
            }

            db.NHANVIENs.Remove(nHANVIEN);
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