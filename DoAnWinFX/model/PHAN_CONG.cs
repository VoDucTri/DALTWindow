namespace DoAnWinFX.model
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class PHAN_CONG
    {
        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public PHAN_CONG()
        {
            PHANQUYENs = new HashSet<PHANQUYEN>();
        }

        [Key]
        [StringLength(10)]
        public string MAPHANCONG { get; set; }

        [Required]
        [StringLength(10)]
        public string CA { get; set; }

        [Required]
        [StringLength(50)]
        public string TENCA { get; set; }

        [System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<PHANQUYEN> PHANQUYENs { get; set; }
    }
}
