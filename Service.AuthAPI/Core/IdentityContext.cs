using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Service.AuthAPI.Core.Entities;

namespace Service.AuthAPI.Core;

public partial class IdentityContext : DbContext
{
 
    public IdentityContext(DbContextOptions<IdentityContext> options):base(options)
    {

    }
    public virtual DbSet<User> Users { get; set; }


    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id).HasName("User_pkey");

            entity.ToTable("User");

            entity.Property(e => e.Id).UseIdentityAlwaysColumn();
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
