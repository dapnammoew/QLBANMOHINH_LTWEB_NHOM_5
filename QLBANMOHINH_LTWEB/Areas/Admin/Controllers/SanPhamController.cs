using System;
using System.Collections.Generic;
using System.Data;
using System.Data.Entity;
using System.IO;
using System.Linq;
using System.Net;
using System.Web;
using System.Web.Mvc;
using QLBANMOHINH_LTWEB.Models;

namespace QLBANMOHINH_LTWEB.Areas.Admin.Controllers
{
    
    public class SanPhamController : BaseController
    {
        private QL_MOHINH db = new QL_MOHINH();

      
        // DANH SÁCH SẢN PHẨM (INDEX)
        
        public ActionResult Index()
        {
            
            var sanPhams = db.SANPHAMs
                             .Include("LOAISANPHAM")
                             .Include("THUONGHIEU")
                             .OrderByDescending(s => s.MASP);
            return View(sanPhams.ToList());
        }

        
        // XEM CHI TIẾT
       
        public ActionResult Details(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            var sanPham = db.SANPHAMs.Find(id);
            if (sanPham == null) return HttpNotFound();

            return View(sanPham);
        }

        
        // TẠO MỚI (CREATE) - GET
       
        public ActionResult Create()
        {
            // Chuẩn bị dữ liệu cho DropdownList
            ViewBag.MALOAI = new SelectList(db.LOAISANPHAMs, "MALOAI", "TENLOAI");
            ViewBag.MATH = new SelectList(db.THUONGHIEUx, "MATH", "TENTH");
            return View();
        }

        
        // TẠO MỚI (CREATE) - POST
        
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create(SANPHAM sanPham, HttpPostedFileBase HinhAnh)
        {
            if (ModelState.IsValid)
            {
                
                db.SANPHAMs.Add(sanPham);
                db.SaveChanges();

                
                if (HinhAnh != null && HinhAnh.ContentLength > 0)
                {
                    
                    string extension = Path.GetExtension(HinhAnh.FileName);
                    string filename = "SP_" + sanPham.MASP + extension;

                    
                    string path = Path.Combine(Server.MapPath("~/Content/images/"), filename);

                    
                    HinhAnh.SaveAs(path);

                    
                    ANHSANPHAM anh = new ANHSANPHAM();
                    anh.MASP = sanPham.MASP;
                    anh.LINKANH = filename;

                    db.ANHSANPHAMs.Add(anh);
                    db.SaveChanges();
                }

                return RedirectToAction("Index");
            }

            
            ViewBag.MALOAI = new SelectList(db.LOAISANPHAMs, "MALOAI", "TENLOAI", sanPham.MALOAI);
            ViewBag.MATH = new SelectList(db.THUONGHIEUx, "MATH", "TENTH", sanPham.MATH);
            return View(sanPham);
        }

        
        // CHỈNH SỬA
        
        public ActionResult Edit(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            SANPHAM sanPham = db.SANPHAMs.Find(id);
            if (sanPham == null) return HttpNotFound();

            
            ViewBag.MALOAI = new SelectList(db.LOAISANPHAMs, "MALOAI", "TENLOAI", sanPham.MALOAI);
            ViewBag.MATH = new SelectList(db.THUONGHIEUx, "MATH", "TENTH", sanPham.MATH);

            return View(sanPham);
        }

        
        // CHỈNH SỬA (EDIT) - POST
        
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(SANPHAM sanPham, HttpPostedFileBase HinhAnh)
        {
            if (ModelState.IsValid)
            {
               
                db.Entry(sanPham).State = EntityState.Modified;
                db.SaveChanges();

               
                if (HinhAnh != null && HinhAnh.ContentLength > 0)
                {
                    
                    var anhCu = db.ANHSANPHAMs.FirstOrDefault(a => a.MASP == sanPham.MASP);

                    string extension = Path.GetExtension(HinhAnh.FileName);
                    string filename = "SP_" + sanPham.MASP + extension;
                    string path = Path.Combine(Server.MapPath("~/Content/images/"), filename);

                    HinhAnh.SaveAs(path);

                    if (anhCu != null)
                    {
                        
                        anhCu.LINKANH = filename;
                        db.Entry(anhCu).State = EntityState.Modified;
                    }
                    else
                    {
                       
                        ANHSANPHAM anhMoi = new ANHSANPHAM();
                        anhMoi.MASP = sanPham.MASP;
                        anhMoi.LINKANH = filename;
                        db.ANHSANPHAMs.Add(anhMoi);
                    }
                    db.SaveChanges();
                }

                return RedirectToAction("Index");
            }

            ViewBag.MALOAI = new SelectList(db.LOAISANPHAMs, "MALOAI", "TENLOAI", sanPham.MALOAI);
            ViewBag.MATH = new SelectList(db.THUONGHIEUx, "MATH", "TENTH", sanPham.MATH);
            return View(sanPham);
        }

        
        // XÓA
        
        public ActionResult Delete(int? id)
        {
            if (id == null) return new HttpStatusCodeResult(HttpStatusCode.BadRequest);

            SANPHAM sanPham = db.SANPHAMs.Find(id);
            if (sanPham == null) return HttpNotFound();

            return View(sanPham);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            SANPHAM sanPham = db.SANPHAMs.Find(id);

           
            var listAnh = db.ANHSANPHAMs.Where(a => a.MASP == id).ToList();
            foreach (var anh in listAnh)
            {
                db.ANHSANPHAMs.Remove(anh);

            
            }

            // Xóa sản phẩm
            db.SANPHAMs.Remove(sanPham);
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