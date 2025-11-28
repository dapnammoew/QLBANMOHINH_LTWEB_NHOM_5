namespace QLBANMOHINH_LTWEB.Models
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("NHAPKHO")]
    public partial class NHAPKHO
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public NHAPKHO()
        {
            CHITIET_NHAPKHO = new HashSet<CHITIET_NHAPKHO>();
        }

        [Key]
        public int MANK { get; set; }

        public DateTime? NGAYNHAP { get; set; }

        public int? MANV { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<CHITIET_NHAPKHO> CHITIET_NHAPKHO { get; set; }

        public virtual NHANVIEN NHANVIEN { get; set; }
    }
}
