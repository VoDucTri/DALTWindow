namespace DoAnWinFX.model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("CTHD")]
    public partial class CTHD
    {
        [Key]
        public int MACTHD { get; set; }

        [Required]
        [StringLength(10)]
        public string MAMONAN { get; set; }

        [StringLength(10)]
        public string MANHANVIEN { get; set; }

        public int? SOLUONG { get; set; }

        public int MAHOADON { get; set; }

        public virtual HoaDon HoaDon { get; set; }

        public virtual MONAN MONAN { get; set; }

        public virtual PHANQUYEN PHANQUYEN { get; set; }
    }
}
