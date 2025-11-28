using QLBANMOHINH_LTWEB.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace QLBANMOHINH_LTWEB.Controllers
{
    public class SanPhamController : Controller
    {
        private QL_MOHINH db = new QL_MOHINH();

      
        // GET:
      
        public ActionResult Index()
        {
            var sanPhams = db.SANPHAMs
                             .Include("LOAISANPHAM") 
                             .Include("THUONGHIEU")
                             .Include("ANHSANPHAMs")
                             .OrderByDescending(s => s.MASP)
                             .Take(8)
                             .ToList();
            
            ViewBag.LoaiSanPhams = db.LOAISANPHAMs.ToList();
            ViewBag.ThuongHieux = db.THUONGHIEUx.ToList(); 

            return View(sanPhams);
        }

        
        // GET:
        public ActionResult DanhSach(int? maloai, int? mathuonghieu, string search, string sapxep)
        {
            var sanPhams = db.SANPHAMs
                             .Include("LOAISANPHAM")
                             .Include("THUONGHIEU")
                             .Include("ANHSANPHAMs")
                             .AsQueryable();

            // TÌM KIẾM
            if (!string.IsNullOrEmpty(search))
            {
                sanPhams = sanPhams.Where(s => s.TENSP.Contains(search));
                ViewBag.CurrentSearch = search; 
            }

            // LỌC THEO LOẠI
            if (maloai != null)
            {
                sanPhams = sanPhams.Where(s => s.MALOAI == maloai);
                
                var loai = db.LOAISANPHAMs.FirstOrDefault(l => l.MALOAI == maloai);
                ViewBag.TenLoaiHienTai = (loai != null) ? loai.TENLOAI : "";
            }

            // LỌC THEO THƯƠNG HIỆU
            if (mathuonghieu != null)
            {
                sanPhams = sanPhams.Where(s => s.MATH == mathuonghieu);
                var th = db.THUONGHIEUx.FirstOrDefault(t => t.MATH == mathuonghieu);
                ViewBag.TenThuongHieuHienTai = (th != null) ? th.TENTH : "";
            }

            // SẮP XẾP
            ViewBag.CurrentSort = sapxep;
            switch (sapxep)
            {
                case "giathap":
                    sanPhams = sanPhams.OrderBy(s => s.GIA);
                    break;
                case "giacao":
                    sanPhams = sanPhams.OrderByDescending(s => s.GIA);
                    break;
                case "tenaz":
                    sanPhams = sanPhams.OrderBy(s => s.TENSP);
                    break;
                case "tenza":
                    sanPhams = sanPhams.OrderByDescending(s => s.TENSP);
                    break;
                default: 
                    sanPhams = sanPhams.OrderByDescending(s => s.MASP);
                    break;
            }

            ViewBag.LoaiSanPhams = db.LOAISANPHAMs.ToList();
            ViewBag.ThuongHieux = db.THUONGHIEUx.ToList();
            ViewBag.Maloai = maloai;
            ViewBag.Mathuonghieu = mathuonghieu;

            return View(sanPhams.ToList());
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            
            var sanPham = db.SANPHAMs
                             .Include("LOAISANPHAM")
                             .Include("THUONGHIEU")
                             .Include("ANHSANPHAMs")
                             .FirstOrDefault(s => s.MASP == id);

            if (sanPham == null)
            {
                return HttpNotFound();
            }
            
            return View(sanPham);
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
 }
