using System;
using System.Collections.Generic;
using ContainerApp.Entities;
using Microsoft.EntityFrameworkCore;

namespace ContainerApp.DataLayer.Data;

public partial class EmpresaContainerContext : DbContext
{
    public EmpresaContainerContext()
    {
    }

    public EmpresaContainerContext(DbContextOptions<EmpresaContainerContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Container> Container { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {

    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Container>(entity =>
        {
            entity.HasKey(e => e.ContainerId).HasName("PK__Containe__037960BBF25D4BDD");

            entity.Property(e => e.Capacity).HasColumnType("decimal(10, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
