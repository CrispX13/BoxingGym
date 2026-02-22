using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using BoxingGym.Api.Domain;

namespace BoxingGym.Api.Infrastructure;

public class AppDbContext : IdentityDbContext<ApplicationUser>
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<Client> Clients => Set<Client>();
    public DbSet<MembershipType> MembershipTypes => Set<MembershipType>();
    public DbSet<ClientMembership> ClientMemberships => Set<ClientMembership>();
    public DbSet<Visit> Visits => Set<Visit>();
    public DbSet<Coach> Coaches => Set<Coach>();
    public DbSet<TrainingGroup> TrainingGroups => Set<TrainingGroup>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder); // важно для Identity!

        // Client
        modelBuilder.Entity<Client>(entity =>
        {
            entity.Property(x => x.FullName).IsRequired().HasMaxLength(200);
            entity.Property(x => x.Status).HasConversion<int>();

            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // MembershipType
        modelBuilder.Entity<MembershipType>(entity =>
        {
            entity.Property(x => x.Name).IsRequired().HasMaxLength(100);
            entity.Property(x => x.Price).HasColumnType("numeric(10,2)");
        });

        // ClientMembership
        modelBuilder.Entity<ClientMembership>(entity =>
        {
            entity.HasOne(x => x.Client)
                .WithMany(c => c.Memberships)
                .HasForeignKey(x => x.ClientId);

            entity.HasOne(x => x.MembershipType)
                .WithMany(mt => mt.ClientMemberships)
                .HasForeignKey(x => x.MembershipTypeId);
        });

        // Visit
        modelBuilder.Entity<Visit>(entity =>
        {
            entity.HasOne(v => v.Client)
                .WithMany(c => c.Visits)
                .HasForeignKey(v => v.ClientId);

            entity.HasOne(v => v.ClientMembership)
                .WithMany(cm => cm.Visits)
                .HasForeignKey(v => v.ClientMembershipId);

            entity.HasOne(v => v.Coach)
                .WithMany()
                .HasForeignKey(v => v.CoachId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(v => v.TrainingGroup)
                .WithMany(g => g.Visits)
                .HasForeignKey(v => v.TrainingGroupId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // Coach
        modelBuilder.Entity<Coach>(entity =>
        {
            entity.Property(x => x.FullName).IsRequired().HasMaxLength(200);

            entity.HasOne(c => c.User)
                .WithMany()
                .HasForeignKey(c => c.UserId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // TrainingGroup
        modelBuilder.Entity<TrainingGroup>(entity =>
        {
            entity.Property(x => x.Name).IsRequired().HasMaxLength(200);

            entity.HasOne(g => g.Coach)
                .WithMany(c => c.Groups)
                .HasForeignKey(g => g.CoachId);
        });
    }
}
