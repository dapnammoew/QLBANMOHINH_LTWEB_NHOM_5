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
    public class NhapKhoController : BaseController
    {
        private QL_MOHINH db = new QL_MOHINH();

        // DANH SÁCH
        public ActionResult Index()
        {
            var nHAPKHOes = db.NHAPKHOes.Include(n => n.NHANVIEN).OrderByDescending(x => x.NGAYNHAP);
            return View(nHAPKHOes.ToList());
        }

        // CHI TIẾT
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

           
            NHAPKHO nHAPKHO = db.NHAPKHOes.Find(id);

            if (nHAPKHO == null) return HttpNotFound();
            return View(nHAPKHO);
        }

        // XÓA
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);
            NHAPKHO nHAPKHO = db.NHAPKHOes.Find(id);
            if (nHAPKHO == null) return HttpNotFound();
            return View(nHAPKHO);
        }

        // XÓA
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            NHAPKHO nHAPKHO = db.NHAPKHOes.Find(id);

            
            var listChiTiet = db.CHITIET_NHAPKHO.Where(x => x.MANK == id).ToList();
            foreach (var item in listChiTiet)
            {
                db.CHITIET_NHAPKHO.Remove(item);
            }

            
            db.NHAPKHOes.Remove(nHAPKHO);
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