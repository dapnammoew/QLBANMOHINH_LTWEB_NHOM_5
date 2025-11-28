using QLBANMOHINH_LTWEB.Models;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;

namespace QLBANMOHINH_LTWEB.Areas.Admin.Controllers
{
    public class KhachHangController : BaseController
    {
        private QL_MOHINH db = new QL_MOHINH();

        // Index
        public ActionResult Index()
        {
            return View(db.KHACHHANGs.ToList());
        }

        // Details
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            KHACHHANG kh = db.KHACHHANGs.Find(id);
            if (kh == null) return HttpNotFound();
            return View(kh);
        }

        // Edit
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            KHACHHANG kh = db.KHACHHANGs.Find(id);
            if (kh == null) return HttpNotFound();
            return View(kh);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(KHACHHANG kh)
        {
            if (ModelState.IsValid)
            {
                db.Entry(kh).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }
            return View(kh);
        }

        // Delete
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            KHACHHANG kh = db.KHACHHANGs.Find(id);
            if (kh == null) return HttpNotFound();
            return View(kh);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            KHACHHANG kh = db.KHACHHANGs.Find(id);

           
            if (kh.DONHANGs.Count > 0)
            {
                ViewBag.Error = "Khách hàng này đã có lịch sử mua hàng, không thể xóa!";
                return View(kh);
            }

            db.KHACHHANGs.Remove(kh);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        protected override void Dispose(bool disposing) { if (disposing) db.Dispose(); base.Dispose(disposing); }
    }
}