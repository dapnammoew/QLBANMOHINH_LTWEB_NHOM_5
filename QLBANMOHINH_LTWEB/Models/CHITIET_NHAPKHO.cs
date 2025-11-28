namespace QLBANMOHINH_LTWEB.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CHITIET_NHAPKHO
    {
        [Key]
        public int MACTNK { get; set; }

        public int? MANK { get; set; }

        public int? MASP { get; set; }

        public int SOLUONG { get; set; }

        public decimal GIANHAP { get; set; }

        public virtual NHAPKHO NHAPKHO { get; set; }

        public virtual SANPHAM SANPHAM { get; set; }
    }
}
