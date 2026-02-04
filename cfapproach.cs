using System;
using System.Data.Entity;
using System.Linq;

namespace codefirst
{
    public class cfapproach : DbContext
    {
        
        public cfapproach()
            : base("name=cfapproach")
        {
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<student>().ToTable("tbl_student");
            modelBuilder.Entity<student>()
                .HasKey(s => s.studentid);
            modelBuilder.Entity<student>()
                .Property(s => s.studentname)
                .HasColumnName("sname")
                .HasColumnType("varchar")
                .HasMaxLength(25)
                .IsRequired();
            modelBuilder.Entity<student>()
                .Property(s => s.DOB)
                .HasColumnType("date")
                .IsOptional();
            modelBuilder.Entity<student>()
                .Property(s => s.phone)
                .HasColumnType("varchar")
                .HasMaxLength(8)
                
                .IsRequired();
            modelBuilder.Entity<student>()
                .Property(s => s.address)
                .HasColumnType("varchar")
                .HasMaxLength(30)
                .IsRequired();

            base.OnModelCreating(modelBuilder);
        }
       public virtual DbSet<student> students { get; set; }
    }

   
}