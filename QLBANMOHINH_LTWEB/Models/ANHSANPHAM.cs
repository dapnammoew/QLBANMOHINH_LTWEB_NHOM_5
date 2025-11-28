namespace QLBANMOHINH_LTWEB.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("ANHSANPHAM")]
    public partial class ANHSANPHAM
    {
        [Key]
        public int MAANH { get; set; }

        public int? MASP { get; set; }

        [StringLength(255)]
        public string LINKANH { get; set; }

        public virtual SANPHAM SANPHAM { get; set; }
    }
}
