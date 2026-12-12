using GiveAid.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace GiveAid.Data
{
    public class ApplicationDbContext : IdentityDbContext<ApplicationUser>
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AdminProfile> Admins => Set<AdminProfile>();
        public DbSet<NGO> NGOs => Set<NGO>();
        public DbSet<Partner> Partners => Set<Partner>();
        public DbSet<Cause> Causes => Set<Cause>();
        public DbSet<Donation> Donations => Set<Donation>();
        public DbSet<Programme> Programmes => Set<Programme>();
        public DbSet<ProgrammeParticipant> ProgrammeParticipants => Set<ProgrammeParticipant>();
        public DbSet<Query> Queries => Set<Query>();
        public DbSet<QueryReply> QueryReplies => Set<QueryReply>();
        public DbSet<Gallery> Galleries => Set<Gallery>();
        public DbSet<AboutPage> AboutPages => Set<AboutPage>();
        public DbSet<Invitation> Invitations => Set<Invitation>();
        public DbSet<ContactMessage> ContactMessages => Set<ContactMessage>();
        public DbSet<FaqItem> FaqItems => Set<FaqItem>();
        public DbSet<SiteSetting> SiteSettings => Set<SiteSetting>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // AdminProfile 1:1 with ApplicationUser
            builder.Entity<AdminProfile>(entity =>
            {
                entity.HasIndex(a => a.UserId).IsUnique();
                entity.HasOne(a => a.User)
                      .WithOne(u => u.AdminProfile)
                      .HasForeignKey<AdminProfile>(a => a.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Cause
            builder.Entity<Cause>(entity =>
            {
                entity.HasIndex(c => c.Slug).IsUnique();
                entity.Property(c => c.GoalAmount).HasPrecision(18, 2);
            });

            // Donation
            builder.Entity<Donation>(entity =>
            {
                entity.HasIndex(d => d.TransactionId).IsUnique();
                entity.Property(d => d.Amount).HasPrecision(18, 2);

                entity.HasOne(d => d.Cause)
                      .WithMany(c => c.Donations)
                      .HasForeignKey(d => d.CauseId)
                      .OnDelete(DeleteBehavior.Restrict);

                entity.HasOne(d => d.User)
                      .WithMany(u => u.Donations)
                      .HasForeignKey(d => d.UserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // Programme
            builder.Entity<Programme>(entity =>
            {
                entity.HasOne(p => p.NGO)
                      .WithMany(n => n.Programmes)
                      .HasForeignKey(p => p.NGOId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // ProgrammeParticipant - prevent duplicate participation requests per user & programme
            builder.Entity<ProgrammeParticipant>(entity =>
            {
                entity.HasIndex(pp => new { pp.ProgrammeId, pp.UserId }).IsUnique();

                entity.HasOne(pp => pp.Programme)
                      .WithMany(p => p.Participants)
                      .HasForeignKey(pp => pp.ProgrammeId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(pp => pp.User)
                      .WithMany(u => u.ProgrammeParticipations)
                      .HasForeignKey(pp => pp.UserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // Query & QueryReply
            builder.Entity<Query>(entity =>
            {
                entity.HasOne(q => q.User)
                      .WithMany(u => u.Queries)
                      .HasForeignKey(q => q.UserId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            builder.Entity<QueryReply>(entity =>
            {
                entity.HasOne(r => r.Query)
                      .WithMany(q => q.Replies)
                      .HasForeignKey(r => r.QueryId)
                      .OnDelete(DeleteBehavior.Cascade);

                entity.HasOne(r => r.AdminUser)
                      .WithMany(u => u.QueryReplies)
                      .HasForeignKey(r => r.AdminUserId)
                      .OnDelete(DeleteBehavior.Restrict);
            });

            // Gallery
            builder.Entity<Gallery>(entity =>
            {
                entity.HasOne(g => g.Programme)
                      .WithMany(p => p.GalleryItems)
                      .HasForeignKey(g => g.ProgrammeId)
                      .OnDelete(DeleteBehavior.SetNull);
            });

            // AboutPage
            builder.Entity<AboutPage>(entity =>
            {
                entity.HasIndex(a => a.Slug).IsUnique();
            });

            // Invitation
            builder.Entity<Invitation>(entity =>
            {
                entity.HasOne(i => i.SenderUser)
                      .WithMany(u => u.Invitations)
                      .HasForeignKey(i => i.SenderUserId)
                      .OnDelete(DeleteBehavior.Cascade);
            });

            // SiteSetting
            builder.Entity<SiteSetting>(entity =>
            {
                entity.HasIndex(s => s.SettingKey).IsUnique();
            });
        }
    }
}
