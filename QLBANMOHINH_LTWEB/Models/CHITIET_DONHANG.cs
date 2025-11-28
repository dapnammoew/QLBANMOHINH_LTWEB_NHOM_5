namespace QLBANMOHINH_LTWEB.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class CHITIET_DONHANG
    {
        [Key]
        public int MACT { get; set; }

        public int? MADH { get; set; }

        public int? MASP { get; set; }

        public int SOLUONG { get; set; }

        public decimal DONGIA { get; set; }

        public virtual DONHANG DONHANG { get; set; }

        public virtual SANPHAM SANPHAM { get; set; }
    }
}
