using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using TaskTracker.Api.Models;

namespace TaskTracker.Api.Data;

public partial class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<TaskItem> TaskItems { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasIndex(e => e.TaskItemId, "IX_Comments_TaskItemId");

            entity.HasOne(d => d.TaskItem).WithMany(p => p.Comments).HasForeignKey(d => d.TaskItemId);
        });

        modelBuilder.Entity<TaskItem>(entity =>
        {
            entity.HasIndex(e => e.ProjectId, "IX_TaskItems_ProjectId");

            entity.HasOne(d => d.Project).WithMany(p => p.TaskItems).HasForeignKey(d => d.ProjectId);
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
