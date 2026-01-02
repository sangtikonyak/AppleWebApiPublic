using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata;

namespace SymBiosBroadbandAPI2.Models.SymBiosBroadband
{
    public partial class SYMBIOSBROADBANDContext : DbContext
    {
        public SYMBIOSBROADBANDContext()
        {
        }

        public SYMBIOSBROADBANDContext(DbContextOptions<SYMBIOSBROADBANDContext> options)
            : base(options)
        {
        }

        public virtual DbSet<Internetusagedetailsarchive> Internetusagedetailsarchives { get; set; } = null!;
        public virtual DbSet<Internetusagedetailscurrent> Internetusagedetailscurrents { get; set; } = null!;

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
            }
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Internetusagedetailsarchive>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("INTERNETUSAGEDETAILSARCHIVE");

                entity.Property(e => e.Id)
                    .ValueGeneratedOnAdd()
                    .HasColumnName("ID");

                entity.Property(e => e.Internetusagedetails).HasColumnName("INTERNETUSAGEDETAILS");

                entity.Property(e => e.Month)
                    .HasMaxLength(2)
                    .IsUnicode(false)
                    .HasColumnName("MONTH");

                entity.Property(e => e.Totalusage)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("TOTALUSAGE");

                entity.Property(e => e.Updatemode)
                    .HasMaxLength(50)
                    .HasColumnName("UPDATEMODE");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("USERID");

                entity.Property(e => e.Username)
                    .HasMaxLength(50)
                    .HasColumnName("USERNAME");

                entity.Property(e => e.Year)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("YEAR");
            });

            modelBuilder.Entity<Internetusagedetailscurrent>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("INTERNETUSAGEDETAILSCURRENT");

                entity.Property(e => e.Internetusagedetails).HasColumnName("INTERNETUSAGEDETAILS");

                entity.Property(e => e.Lastsynced)
                    .HasColumnType("datetime")
                    .HasColumnName("LASTSYNCED");

                entity.Property(e => e.Totalusage)
                    .HasMaxLength(50)
                    .HasColumnName("TOTALUSAGE");

                entity.Property(e => e.Updatemode)
                    .HasMaxLength(50)
                    .HasColumnName("UPDATEMODE");

                entity.Property(e => e.Userid)
                    .HasMaxLength(12)
                    .IsUnicode(false)
                    .HasColumnName("USERID");

                entity.Property(e => e.Username)
                    .HasMaxLength(20)
                    .HasColumnName("USERNAME");
            });

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
