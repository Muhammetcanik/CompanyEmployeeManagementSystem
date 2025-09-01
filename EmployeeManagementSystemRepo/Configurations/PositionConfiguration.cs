using Microsoft.Data.SqlClient;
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
    public class PositionConfiguration : IEntityTypeConfiguration<Position>
    {
        public void Configure(EntityTypeBuilder<Position> builder)
        {
            builder.Property(x => x.Title)
                .IsRequired();
            builder.Property(x => x.MaxSalary)
                .IsRequired()
                .HasColumnType("decimal(10,2)");
            builder.Property(x => x.MinSalary)
                .IsRequired()
                .HasColumnType("decimal(10,2)");

            builder.HasMany(p => p.Employees)
                .WithOne(e => e.Position)
                .HasForeignKey(e => e.PositionId)
                .OnDelete(DeleteBehavior.NoAction);

            builder.HasData(
    new Position { Id = 1, Title = "Junior Developer", MinSalary = 2200, MaxSalary = 5000 },
    new Position { Id = 2, Title = "Senior Developer", MinSalary = 6000, MaxSalary = 12000 },
    new Position { Id = 3, Title = "HR Manager", MinSalary = 5000, MaxSalary = 10000 }
);


        }
    }
}
