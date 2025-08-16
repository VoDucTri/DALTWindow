using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace DoAnWinFX.model
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model117")
        {
        }

        public virtual DbSet<BAN> BANs { get; set; }
        public virtual DbSet<CTHD> CTHDs { get; set; }
        public virtual DbSet<HoaDon> HoaDons { get; set; }
        public virtual DbSet<LOAI> LOAIs { get; set; }
        public virtual DbSet<MONAN> MONANs { get; set; }
        public virtual DbSet<PHAN_CONG> PHAN_CONG { get; set; }
        public virtual DbSet<PHANQUYEN> PHANQUYENs { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<BAN>()
                .Property(e => e.MABAN)
                .IsFixedLength();

            modelBuilder.Entity<BAN>()
                .HasMany(e => e.HoaDons)
                .WithRequired(e => e.BAN)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<CTHD>()
                .Property(e => e.MAMONAN)
                .IsFixedLength();

            modelBuilder.Entity<CTHD>()
                .Property(e => e.MANHANVIEN)
                .IsFixedLength();

            modelBuilder.Entity<HoaDon>()
                .Property(e => e.MABAN)
                .IsFixedLength();

            modelBuilder.Entity<HoaDon>()
                .HasMany(e => e.CTHDs)
                .WithRequired(e => e.HoaDon)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<LOAI>()
                .Property(e => e.MALOAI)
                .IsFixedLength();

            modelBuilder.Entity<LOAI>()
                .Property(e => e.TENLOAI)
                .IsFixedLength();

            modelBuilder.Entity<LOAI>()
                .HasMany(e => e.MONANs)
                .WithRequired(e => e.LOAI)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<MONAN>()
                .Property(e => e.MAMONAN)
                .IsFixedLength();

            modelBuilder.Entity<MONAN>()
                .Property(e => e.MALOAI)
                .IsFixedLength();

            modelBuilder.Entity<MONAN>()
                .HasMany(e => e.CTHDs)
                .WithRequired(e => e.MONAN)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<PHAN_CONG>()
                .Property(e => e.MAPHANCONG)
                .IsFixedLength();

            modelBuilder.Entity<PHAN_CONG>()
                .Property(e => e.CA)
                .IsFixedLength();

            modelBuilder.Entity<PHANQUYEN>()
                .Property(e => e.MANHANVIEN)
                .IsFixedLength();

            modelBuilder.Entity<PHANQUYEN>()
                .Property(e => e.SDT)
                .IsFixedLength();

            modelBuilder.Entity<PHANQUYEN>()
                .Property(e => e.GIOITINH)
                .IsFixedLength();

            modelBuilder.Entity<PHANQUYEN>()
                .Property(e => e.MAPHANCONG)
                .IsFixedLength();
        }
    }
}
