using IdeaBoxApp.Models;
using Microsoft.EntityFrameworkCore;

namespace IdeaBoxApp.Data;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users => Set<User>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<Idea> Ideas => Set<Idea>();
    public DbSet<IdeaVote> IdeaVotes => Set<IdeaVote>();
    public DbSet<IdeaBenefit> IdeaBenefits => Set<IdeaBenefit>();
    public DbSet<IdeaChallenge> IdeaChallenges => Set<IdeaChallenge>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(entity =>
        {
            entity.ToTable("Users");
            entity.Property(u => u.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        modelBuilder.Entity<Project>(entity =>
        {
            entity.ToTable("Projects");
            entity.Property(p => p.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(p => p.IsFinished).HasDefaultValue(false);

            entity.HasOne(p => p.CreatedByUser)
                .WithMany(u => u.CreatedProjects)
                .HasForeignKey(p => p.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Idea>(entity =>
        {
            entity.ToTable("Ideas");
            entity.Property(i => i.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.Property(i => i.ApprovalStatus)
                .HasDefaultValue(IdeaApprovalStatus.Pending)
                .HasSentinel(IdeaApprovalStatus.Pending);

            entity.HasOne(i => i.Project)
                .WithMany(p => p.Ideas)
                .HasForeignKey(i => i.ProjectId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.CreatedByUser)
                .WithMany(u => u.CreatedIdeas)
                .HasForeignKey(i => i.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(i => i.ReviewedByUser)
                .WithMany(u => u.ReviewedIdeas)
                .HasForeignKey(i => i.ReviewedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IdeaVote>(entity =>
        {
            entity.ToTable("IdeaVotes");
            entity.Property(v => v.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
            entity.HasIndex(v => new { v.IdeaId, v.UserId }).IsUnique();

            entity.HasOne(v => v.Idea)
                .WithMany(i => i.IdeaVotes)
                .HasForeignKey(v => v.IdeaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(v => v.User)
                .WithMany(u => u.IdeaVotes)
                .HasForeignKey(v => v.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IdeaBenefit>(entity =>
        {
            entity.ToTable("IdeaBenefits");
            entity.Property(b => b.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(b => b.Idea)
                .WithMany(i => i.IdeaBenefits)
                .HasForeignKey(b => b.IdeaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(b => b.CreatedByUser)
                .WithMany(u => u.CreatedIdeaBenefits)
                .HasForeignKey(b => b.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<IdeaChallenge>(entity =>
        {
            entity.ToTable("IdeaChallenges");
            entity.Property(c => c.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(c => c.Idea)
                .WithMany(i => i.IdeaChallenges)
                .HasForeignKey(c => c.IdeaId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(c => c.CreatedByUser)
                .WithMany(u => u.CreatedIdeaChallenges)
                .HasForeignKey(c => c.CreatedByUserId)
                .OnDelete(DeleteBehavior.Restrict);
        });
    }
}
