using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using RetailDBFirst.Models;

namespace RetailDBFirst.Data;

public partial class RetailDbContext : DbContext
{
    public RetailDbContext(DbContextOptions<RetailDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Dept> Depts { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Dept>(entity =>
        {
            entity.HasKey(e => e.DeptNo);

            entity.Property(e => e.Dname)
                .HasMaxLength(50)
                .HasColumnName("DName");
            entity.Property(e => e.Location).HasMaxLength(50);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
