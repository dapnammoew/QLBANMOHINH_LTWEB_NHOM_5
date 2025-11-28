namespace QLBANMOHINH_LTWEB.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("SANPHAM")]
    public partial class SANPHAM
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public SANPHAM()
        {
            ANHSANPHAMs = new HashSet<ANHSANPHAM>();
            CHITIET_DONHANG = new HashSet<CHITIET_DONHANG>();
            CHITIET_NHAPKHO = new HashSet<CHITIET_NHAPKHO>();
        }

        [Key]
        public int MASP { get; set; }

        [Required]
        [StringLength(200)]
        public string TENSP { get; set; }

        public int? MALOAI { get; set; }

        public int? MATH { get; set; }

        public decimal GIA { get; set; }

        public string MOTA { get; set; }

        public int? SOLUONGTON { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<ANHSANPHAM> ANHSANPHAMs { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CHITIET_DONHANG> CHITIET_DONHANG { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CHITIET_NHAPKHO> CHITIET_NHAPKHO { get; set; }

        public virtual LOAISANPHAM LOAISANPHAM { get; set; }

        public virtual THUONGHIEU THUONGHIEU { get; set; }
    }
}
