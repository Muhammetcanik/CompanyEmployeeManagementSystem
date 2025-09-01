using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using StockApp.Core2.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ManagementSystemApp.Repo2.Configurations
{
    public class EmployeeConfiguration : IEntityTypeConfiguration<Employee>
    {
        public void Configure(EntityTypeBuilder<Employee> builder)
        {
            builder.Property(x => x.FirstName)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x => x.LastName)
                .IsRequired()
                .HasMaxLength(100);
            builder.Property(x=>x.Email)
                .IsRequired()
                .HasMaxLength(100);
            builder.HasIndex(x => x.Email)
                .IsUnique();
            builder.Property(x => x.Tc)
                .IsRequired()
                .HasMaxLength(11);
            builder.HasIndex(x => x.Tc)
                .IsUnique();         
            builder.Property(x => x.Salary)
                .IsRequired()
                .HasColumnType("decimal(10,2)");
            builder.HasOne(e => e.Department)
                .WithMany(d => d.Employees)
                .HasForeignKey(e => e.DepartmentId)
                .OnDelete(DeleteBehavior.NoAction);
            builder.HasOne(e=>e.Position)
                .WithMany(p=>p.Employees)
                .HasForeignKey(e=>e.PositionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(
    new Employee
    {
        Id = 1,
        FirstName = "Ahmet",
        LastName = "Yılmaz",
        Tc = "11111111111",
        Email = "ahmet.yilmaz@example.com",
        Phone = "05551112233",
        Salary = 25000,
        HireDate = DateTime.Now.AddDays(10),
        DepartmentId = 1,
        PositionId = 1
    },
    new Employee
    {
        Id = 2,
        FirstName = "Ayşe",
        LastName = "Kara",
        Tc = "22222222222",
        Email = "ayse.kara@example.com",
        Phone = "05554443322",
        Salary = 30000,
        HireDate = DateTime.Now.AddDays(15),
        DepartmentId = 2,
        PositionId = 3
    },
    new Employee
    {
        Id = 3,
        FirstName = "Mehmet",
        LastName = "Demir",
        Tc = "33333333333",
        Email = "mehmet.demir@example.com",
        Phone = "05556667788",
        Salary = 36000,
        HireDate = DateTime.Now.AddDays(5),
        DepartmentId = 1,
        PositionId = 2
    }
);

        }
    }
}
