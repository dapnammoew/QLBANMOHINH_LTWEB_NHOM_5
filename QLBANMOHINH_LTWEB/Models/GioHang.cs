using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;

namespace QLBANMOHINH_LTWEB.Models
{
    public class GioHang
    {
        QL_MOHINH db = new QL_MOHINH();

        public int iMasp { get; set; }
        public string sTensp { get; set; }
        public string sAnhbia { get; set; }
        public double dDongia { get; set; }
        public int iSoluong { get; set; }

        // Thành tiền = Số lượng * Đơn giá
        public double dThanhtien
        {
            get { return iSoluong * dDongia; }
        }

        // Hàm tạo cho giỏ hàng (Lấy thông tin từ DB dựa vào Mã SP)
        public GioHang(int Masp)
        {
            iMasp = Masp;
            SANPHAM sp = db.SANPHAMs.Single(n => n.MASP == iMasp);
            sTensp = sp.TENSP;

            // Lấy ảnh đầu tiên, nếu không có thì dùng default
            var anh = sp.ANHSANPHAMs.FirstOrDefault();
            sAnhbia = (anh != null) ? anh.LINKANH : "default.jpg";

            dDongia = double.Parse(sp.GIA.ToString());
            iSoluong = 1; // Mặc định là 1 khi mới thêm
        }
    }
}