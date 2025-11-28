using QLBANMOHINH_LTWEB.Models;
using System.Linq;
using System.Web; // Cần thiết cho Session, TempData
using System.Web.Mvc;

namespace QLBANMOHINH_LTWEB.Controllers
{
    public class AccountController : Controller
    {
        private QL_MOHINH db = new QL_MOHINH();

        // ========== ĐĂNG KÝ (GET) ==========
        [HttpGet]
        public ActionResult DangKy()
        {
            return View();
        }

        // ========== ĐĂNG KÝ (POST) ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangKy(NGUOIDUNG model)
        {
            if (!ModelState.IsValid)
                return View(model);

            // Kiểm tra EMAIL
            var checkEmail = db.NGUOIDUNGs.FirstOrDefault(x => x.EMAIL == model.EMAIL);
            if (checkEmail != null)
            {
                ViewBag.Loi = "Email đã tồn tại!";
                return View(model);
            }

            // Kiểm tra TÊN ĐĂNG NHẬP
            var checkUsername = db.NGUOIDUNGs.FirstOrDefault(x => x.TENDANGNHAP == model.TENDANGNHAP);
            if (checkUsername != null)
            {
                ViewBag.Loi = "Tên đăng nhập đã tồn tại!";
                return View(model);
            }

            model.PHANQUYEN = "USER";
            db.NGUOIDUNGs.Add(model);
            db.SaveChanges();

            // Thông báo đăng nhập thành công
            TempData["ThanhCong"] = "Đăng ký thành công! Mời bạn đăng nhập.";
            return RedirectToAction("DangNhap");
        }


        // ========== ĐĂNG NHẬP (GET) ==========
        [HttpGet]
        public ActionResult DangNhap(string returnUrl)
        {
            ViewBag.ReturnUrl = returnUrl;
            return View();
        }

        // ========== ĐĂNG NHẬP (POST) ==========
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult DangNhap(string tendangnhap, string matkhau, string returnUrl)
        {
            var user = db.NGUOIDUNGs
                .FirstOrDefault(x => x.TENDANGNHAP == tendangnhap && x.MATKHAU == matkhau);

            if (user == null)
            {

                ViewBag.Loi = "Sai tên đăng nhập hoặc mật khẩu!";
                return View();
            }

            
            Session["UserID"] = user.USERID;
            Session["HoTen"] = user.HOTEN;
            Session["VaiTro"] = user.PHANQUYEN;

            //Quay lại trang thanh toán
            if (!string.IsNullOrEmpty(returnUrl))
            {
                return Redirect(returnUrl);
            }

            if (user.PHANQUYEN == "ADMIN")
            {
            
                return RedirectToAction("Index", "Home", new {area = "Admin"});
            }

            return RedirectToAction("Index", "SanPham");
        }

        // ========== ĐĂNG XUẤT ==========
        public ActionResult DangXuat()
        {
            Session.Clear();
            return RedirectToAction("DangNhap");
        }

        // Giải phóng tài nguyên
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