using System;
using System.Data.Entity;
using System.Linq;

namespace assign
{
    public class Model1 : DbContext
    {
        
        public Model1()
            : base("name=Model1")
        {
        }
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            
            modelBuilder.Entity<Employee>().ToTable("employee");
            modelBuilder.Entity<Employee>()
                .HasKey(e => e.EmpId);

            modelBuilder.Entity<Employee>()
                .Property(e => e.EmpName)
                .HasColumnName("empname")
                .HasColumnType("varchar")
                .HasMaxLength(25)
                .IsRequired();

            modelBuilder.Entity<Employee>()
                .Property(e => e.DeptId)
                .HasColumnName("DeptId")
                .HasColumnType("int")
                .IsRequired();

            modelBuilder.Entity<Employee>()
                .Property(e => e.Salary)
                .HasColumnName("salary")
                .HasColumnType("int")
                .IsRequired();

            modelBuilder.Entity<Employee>()
                .Property(e => e.DOB)
                .HasColumnName("dateOfBirth")
                .HasColumnType("date")
                .IsRequired();

            modelBuilder.Entity<Department>().ToTable("department");
            modelBuilder.Entity<Department>()
                .HasKey(d => d.DeptId);

            modelBuilder.Entity<Department>()
                .Property(d => d.DeptName)
                .HasColumnName("deptname")
                .HasColumnType("varchar")
                .HasMaxLength(50)
                .IsRequired();

            modelBuilder.Entity<Department>()
                .Property(d => d.Manager)
                .HasColumnName("manager")
                .HasColumnType("varchar")
                .HasMaxLength(50);

            modelBuilder.Entity<Department>()
                .Property(d => d.DepartmentEdit)
                .HasColumnName("departmentedit")
                .IsRowVersion(); 
            modelBuilder.Entity<Employee>()
                .HasRequired(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DeptId);

            base.OnModelCreating(modelBuilder);
        }

        
        public virtual DbSet<Employee> Employees { get; set; }
        public virtual DbSet<Department> Departments { get; set; }


    }


}