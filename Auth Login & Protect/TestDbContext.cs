using System;
using System.Collections.Generic;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Auth_Login___Protect;

public partial class TestDbContext : IdentityDbContext<ApplicationUser>
{

    public TestDbContext(DbContextOptions<TestDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Profile> Profiles { get; set; }

    
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        // Identity's configuration
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Profile>(entity =>
        {
            entity
                .HasKey(e => e.Id);
                            
            entity.Property(e => e.Salary)
                .HasColumnType("decimal(18, 0)")
                .HasColumnName("salary");
            
        });

        modelBuilder.Entity<Profile>().HasOne(d => d.User)
            .WithOne(d => d.Profile)
            .HasForeignKey<Profile>(d => d.UserId);

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
