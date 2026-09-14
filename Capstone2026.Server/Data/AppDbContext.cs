using System;
using System.Collections.Generic;
using Capstone2026.Server.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;

namespace Capstone2026.Server.Data;

public partial class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public AppDbContext()
    {
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Assignment> Assignments { get; set; }

    public virtual DbSet<Board> Boards { get; set; }

    public virtual DbSet<Comment> Comments { get; set; }

    public virtual DbSet<Issue> Issues { get; set; }

    public virtual DbSet<IssueType> IssueTypes { get; set; }

    public virtual DbSet<Priority> Priorities { get; set; }

    public virtual DbSet<Project> Projects { get; set; }

    public virtual DbSet<ProjectUser> ProjectUsers { get; set; }

    public virtual DbSet<Models.TaskStatus> TaskStatuses { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Assignment>(entity =>
        {
            entity.HasKey(e => e.AssignmentId).HasName("PK__Assignme__32499E770230A0CB");

            entity.ToTable("Assignment");

            entity.Property(e => e.FileName).HasMaxLength(255);
            entity.Property(e => e.FilePath).HasMaxLength(255);

            entity.HasOne(d => d.Issue).WithMany(p => p.Assignments)
                .HasForeignKey(d => d.IssueId)
                .HasConstraintName("FK__Assignmen__Issue__04E4BC85");

            entity.HasOne(d => d.User).WithMany(p => p.Assignments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Assignmen__UserI__03F0984C");
        });

        modelBuilder.Entity<Board>(entity =>
        {
            entity.HasKey(e => e.BoardId).HasName("PK__Board__F9646BF2C21410CA");

            entity.ToTable("Board");

            entity.Property(e => e.BoardName).HasMaxLength(100);
            entity.Property(e => e.EndDate).HasColumnType("datetime");
            entity.Property(e => e.StartDate).HasColumnType("datetime");
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .HasDefaultValue("Active");

            entity.HasOne(d => d.Project).WithMany(p => p.Boards)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__Board__ProjectId__5AEE82B9");
        });

        modelBuilder.Entity<Comment>(entity =>
        {
            entity.HasKey(e => e.CommentId).HasName("PK__Comment__C3B4DFCADFE5B9B7");

            entity.ToTable("Comment");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");

            entity.HasOne(d => d.Issue).WithMany(p => p.Comments)
                .HasForeignKey(d => d.IssueId)
                .HasConstraintName("FK__Comment__IssueId__7D439ABD");

            entity.HasOne(d => d.User).WithMany(p => p.Comments)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Comment__UserId__7E37BEF6");
        });

        modelBuilder.Entity<Issue>(entity =>
        {
            entity.HasKey(e => e.IssueId).HasName("PK__Issue__6C8616049A8C9E82");

            entity.ToTable("Issue");

            entity.Property(e => e.Title).HasMaxLength(255);

            entity.HasOne(d => d.AssignedTo).WithMany(p => p.IssueAssignedTos)
                .HasForeignKey(d => d.AssignedToId)
                .HasConstraintName("FK__Issue__AssignedT__75A278F5");

            entity.HasOne(d => d.Board).WithMany(p => p.Issues)
                .HasForeignKey(d => d.BoardId)
                .HasConstraintName("FK__Issue__BoardId__73BA3083");

            entity.HasOne(d => d.CreatedBy).WithMany(p => p.IssueCreatedBies)
                .HasForeignKey(d => d.CreatedById)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Issue__CreatedBy__74AE54BC");

            entity.HasOne(d => d.Priority).WithMany(p => p.Issues)
                .HasForeignKey(d => d.PriorityId)
                .HasConstraintName("FK__Issue__PriorityI__76969D2E");

            entity.HasOne(d => d.Project).WithMany(p => p.Issues)
                .HasForeignKey(d => d.ProjectId)
                .HasConstraintName("FK__Issue__ProjectId__72C60C4A");

            entity.HasOne(d => d.Status).WithMany(p => p.Issues)
                .HasForeignKey(d => d.StatusId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__Issue__StatusId__778AC167");
        });

        modelBuilder.Entity<IssueType>(entity =>
        {
            entity.HasKey(e => e.IssueTypeId).HasName("PK__IssueTyp__6CC41B794A57D0D1");

            entity.ToTable("IssueType");

            entity.Property(e => e.IssueTypeId).ValueGeneratedNever();
            entity.Property(e => e.IssueTypeName).HasMaxLength(100);
        });

        modelBuilder.Entity<Priority>(entity =>
        {
            entity.HasKey(e => e.PriorityId).HasName("PK__Priority__D0A3D0BE2CFF6D37");

            entity.ToTable("Priority");

            entity.Property(e => e.PriorityId).ValueGeneratedNever();
            entity.Property(e => e.PriorityName).HasMaxLength(100);
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId).HasName("PK__Project__761ABED0B3249827");

            entity.ToTable("Project");

            entity.Property(e => e.ProjectId).HasColumnName("ProjectID");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.ProjectDescription).HasMaxLength(255);
            entity.Property(e => e.ProjectName).HasMaxLength(100);
        });

        modelBuilder.Entity<ProjectUser>(entity =>
        {
            entity.HasKey(e => new { e.UserId, e.ProjectId });

            entity.ToTable("ProjectUser");

            entity.Property(e => e.Role)
                .HasMaxLength(50)
                .HasDefaultValue("Member");

            entity.HasOne(d => d.Project).WithMany(p => p.ProjectUsers)
                .HasForeignKey(d => d.ProjectId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjectUs__Proje__5441852A");

            entity.HasOne(d => d.User).WithMany(p => p.ProjectUsers)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK__ProjectUs__UserI__534D60F1");
        });

        modelBuilder.Entity<Models.TaskStatus>(entity =>
        {
            entity.HasKey(e => e.TaskStatusId).HasName("PK__TaskStat__C023DD6C095A7E93");

            entity.ToTable("TaskStatus");

            entity.Property(e => e.TaskStatusId).ValueGeneratedNever();
            entity.Property(e => e.TaskStatusName).HasMaxLength(100);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("User");

            entity.Property(e => e.Id)
                .HasColumnName("UserId");

            entity.Property(e => e.UserName)
                .HasColumnName("Username")
                .HasMaxLength(50);

            entity.Property(e => e.NormalizedUserName)
                .HasMaxLength(50);

            entity.Property(e => e.Email)
                .HasMaxLength(100);

            entity.Property(e => e.NormalizedEmail)
                .HasMaxLength(100);

            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255);

            entity.Property(e => e.SecurityStamp)
                .HasMaxLength(255);

            entity.Property(e => e.ConcurrencyStamp)
                .HasMaxLength(255);

            entity.HasIndex(e => e.NormalizedUserName)
                .IsUnique();

            entity.HasIndex(e => e.NormalizedEmail);
        });


        // Seed data

        modelBuilder.Entity<Models.TaskStatus>().HasData(
            new Models.TaskStatus
            {
                TaskStatusId = 1,
                TaskStatusName = "To Do"
            },
            new Models.TaskStatus
            {
                TaskStatusId = 2,
                TaskStatusName = "In Progress"
            },
            new Models.TaskStatus
            {
                TaskStatusId = 3,
                TaskStatusName = "In Review"
            },
            new Models.TaskStatus
            {
                TaskStatusId = 4,
                TaskStatusName = "Done"
            }
        );

        modelBuilder.Entity<Priority>().HasData(
            new Priority
            {
                PriorityId = 1,
                PriorityName = "Low"
            },
            new Priority
            {
                PriorityId = 2,
                PriorityName = "Medium"
            },
            new Priority
            {
                PriorityId = 3,
                PriorityName = "High"
            },
            new Priority
            {
                PriorityId = 4,
                PriorityName = "Critical"
            }
        );

        modelBuilder.Entity<Project>().HasData(
            new Project
            {
                ProjectId = 1,
                ProjectName = "Zezima Development",
                ProjectDescription = "Development project for the Zezima application.",
                CreatedDate = new DateTime(2026, 9, 14)
            }
        );

        modelBuilder.Entity<Board>().HasData(
            new Board
            {
                BoardId = 1,
                ProjectId = 1,
                BoardName = "Main Board",
                StartDate = new DateTime(2026, 9, 14),
                EndDate = null,
                Status = "Active"
            }
        );

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
