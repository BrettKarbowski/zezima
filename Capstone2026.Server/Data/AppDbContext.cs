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

    public DbSet<Backlog> Backlogs => Set<Backlog>();

    public DbSet<Board> Boards => Set<Board>();

    public DbSet<Models.Task> Tasks => Set<Models.Task>();

    public DbSet<TaskAssignment> TaskAssignments => Set<TaskAssignment>();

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
            entity.ToTable("Backlogs");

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

            entity.Property(e => e.StartDate)
                  .HasColumnType("date");

            entity.Property(e => e.EndDate)
                  .HasColumnType("date");

            entity.Property(e => e.SprintGoal)
                .HasColumnType("text");
        });

        // Task
        modelBuilder.Entity<Models.Task>(entity =>
        {
            entity.HasKey(e => e.TaskId);

            entity.Property(e => e.Title)
                .IsRequired()
                .HasMaxLength(200);

            entity.Property(e => e.Description)
                .IsRequired()
                .HasColumnType("text");

            entity.Property(e => e.IsArchived)
                .IsRequired()
                .HasDefaultValue(false);

            // Flexible task information, mainly including TaskType, Status, and Priority.
            //
            // Example:
            //
            // {
            //     "taskType": "Bug",
            //     "status": "InProgress",
            //     "priority": "High"
            // }
            entity.Property(e => e.TaskDetails)
                .HasColumnType("jsonb");

            // Historical revisions of the task, stored as JSON.
            entity.Property(e => e.RevisionHistory)
                .HasColumnType("jsonb");

            // Attachments belong entirely to the task, and are stored as JSON.
            entity.Property(e => e.Attachments)
                .HasColumnType("jsonb");

            // Comments will only be visible from the task itself.
            entity.Property(e => e.Comments)
                .HasColumnType("jsonb");

            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            entity.Property(e => e.LastUpdatedAt)
                .HasDefaultValueSql("CURRENT_TIMESTAMP");

            // Task to Board
            entity.HasOne(e => e.Board)
                .WithMany(e => e.Tasks)
                .HasForeignKey(e => e.BoardId)
                .OnDelete(DeleteBehavior.SetNull);

            // Task to Backlog, used as the default access point for tasks on a project
            entity.HasOne(e => e.Backlog)
                .WithMany(e => e.Tasks)
                .HasForeignKey(e => e.BacklogId)
                .OnDelete(DeleteBehavior.Cascade);

            // Task to CreatedBy (User) - used for tracking data
            entity.HasOne(e => e.CreatedBy)
                .WithMany(e => e.CreatedTasks)
                .HasForeignKey(e => e.CreatedById)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Task Assignment - joining table for keeping track of users assigned to specific tasks
        modelBuilder.Entity<TaskAssignment>(entity =>
        {
            // A task/user pair can only exist once.
            entity.HasKey(e => new
            {
                e.TaskId,
                e.UserId
            });

            // Task to Assignment
            entity.HasOne(e => e.Task)
                .WithMany(e => e.Assignments)
                .HasForeignKey(e => e.TaskId)
                .OnDelete(DeleteBehavior.Cascade);

            // User to Assignment
            entity.HasOne(e => e.User)
                .WithMany(e => e.TaskAssignments)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}