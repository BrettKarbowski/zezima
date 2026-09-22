using Capstone2026.Server.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace Capstone2026.Server.Data;

public class AppDbContext : IdentityDbContext<User, IdentityRole<int>, int>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Project> Projects => Set<Project>();

    public DbSet<ProjectMember> ProjectMembers => Set<ProjectMember>();

    public DbSet<Board> Boards => Set<Board>();

    public DbSet<Issue> Issues => Set<Issue>();

    public DbSet<IssueAssignment> IssueAssignments => Set<IssueAssignment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User - Asp.Net Identity based table
        modelBuilder.Entity<User>(entity =>
        {
            // Use our existing User table rather than AspNetUsers.
            entity.ToTable("User");

            entity.HasKey(e => e.Id);

            // Rename Id to UserId
            entity.Property(e => e.Id)
                .HasColumnName("UserId");

            // Rename UserName to Username
            entity.Property(e => e.UserName)
                .HasColumnName("Username")
                .HasMaxLength(50);

            entity.Property(e => e.Email)
                .HasMaxLength(100);
        });

        // Project
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(e => e.ProjectId);

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .HasColumnType("text");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.IsArchived)
                .IsRequired()
                .HasDefaultValue(false);
        });

        // ProjectMember - joining table for User and Project, includes a Role property for future permission changes
        modelBuilder.Entity<ProjectMember>(entity =>
        {
            // A user can only belong to a project once.
            entity.HasKey(e => new
            {
                e.UserId,
                e.ProjectId
            });

            entity.Property(e => e.Role)
                .IsRequired()
                .HasMaxLength(50);

            // User to ProjectMember
            entity.HasOne(e => e.User)
                .WithMany(e => e.ProjectMembers)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Project to ProjectMember
            entity.HasOne(e => e.Project)
                .WithMany(e => e.Members)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Backlog
        modelBuilder.Entity<Backlog>(entity =>
        {
            entity.HasKey(e => e.BacklogId);

            entity.HasOne(e => e.Project)
                .WithOne(e => e.Backlog)
                .HasForeignKey<Backlog>(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasIndex(e => e.ProjectId)
                .IsUnique();
        });

        // Board
        modelBuilder.Entity<Board>(entity =>
        {
            entity.ToTable("Boards");

            entity.HasKey(e => e.BoardId);

            entity.Property(e => e.BoardId)
                .ValueGeneratedOnAdd();

            entity.Property(e => e.Name)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Status)
                .HasMaxLength(50);

            // Project to Board
            entity.HasOne(e => e.Project)
                .WithMany(e => e.Boards)
                .HasForeignKey(e => e.ProjectId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.Property(e => e.IsArchived)
                .IsRequired()
                .HasDefaultValue(false);
        });

        // Issue
        modelBuilder.Entity<Issue>(entity =>
        {
            entity.HasKey(e => e.IssueId);

            entity.Property(e => e.Description)
                .IsRequired()
                .HasColumnType("text");

            entity.Property(e => e.IsArchived)
                .IsRequired()
                .HasDefaultValue(false);

            // Flexible issue information, mainly including IssueType, Status, and Priority.
            //
            // Example:
            //
            // {
            //     "issueType": "Bug",
            //     "status": "InProgress",
            //     "priority": "High"
            // }
            entity.Property(e => e.IssueDetails)
                .HasColumnType("jsonb");

            // Historical revisions of the issue, stored as JSON.
            entity.Property(e => e.RevisionHistory)
                .HasColumnType("jsonb");

            // Attachments belong entirely to the issue, and are stored as JSON.
            entity.Property(e => e.Attachments)
                .HasColumnType("jsonb");

            // Comments will only be visible from the issue itself.
            entity.Property(e => e.Comments)
                .HasColumnType("jsonb");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.LastUpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Issue to Board
            entity.HasOne(e => e.Board)
                .WithMany(e => e.Issues)
                .HasForeignKey(e => e.BoardId)
                .OnDelete(DeleteBehavior.SetNull);

            // Issue to Backlog, used as the default access point for issues on a project
            entity.HasOne(e => e.Backlog)
                .WithMany(e => e.Issues)
                .HasForeignKey(e => e.BacklogId)
                .OnDelete(DeleteBehavior.Cascade);

            // Issue to CreatedBy (User) - used for tracking data
            entity.HasOne(e => e.CreatedBy)
                .WithMany(e => e.CreatedIssues)
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Issue Assignment - joining table for keeping track of users assigned to specific issues
        modelBuilder.Entity<IssueAssignment>(entity =>
        {
            // An issue/user pair can only exist once.
            entity.HasKey(e => new
            {
                e.IssueId,
                e.UserId
            });

            // Issue to Assignment
            entity.HasOne(e => e.Issue)
                .WithMany(e => e.Assignments)
                .HasForeignKey(e => e.IssueId)
                .OnDelete(DeleteBehavior.Cascade);

            // User to Assignment
            entity.HasOne(e => e.User)
                .WithMany(e => e.IssueAssignments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}