#pragma warning disable CS8981
using Microsoft.EntityFrameworkCore;
using ngo_project_for_e_project.Models;

namespace ngo_project_for_e_project.Data
{
    public class sqldb : DbContext
    {
        public sqldb(DbContextOptions<sqldb> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; } = null!;
        public DbSet<Cause> Causes { get; set; } = null!;
        public DbSet<Donation> Donations { get; set; } = null!;
        public DbSet<PaymentTransaction> PaymentTransactions { get; set; } = null!;
        public DbSet<Ngo> Ngos { get; set; } = null!;
        public DbSet<Partner> Partners { get; set; } = null!;
        public DbSet<Programme> Programmes { get; set; } = null!;
        public DbSet<ProgrammeInterest> ProgrammeInterests { get; set; } = null!;
        public DbSet<GalleryItem> GalleryItems { get; set; } = null!;
        public DbSet<Query> Queries { get; set; } = null!;
        public DbSet<QueryReply> QueryReplies { get; set; } = null!;
        public DbSet<ContactMessage> ContactMessages { get; set; } = null!;
        public DbSet<AboutPage> AboutPages { get; set; } = null!;
        public DbSet<HelpArticle> HelpArticles { get; set; } = null!;
        public DbSet<InvitationLog> InvitationLogs { get; set; } = null!;
        public DbSet<SiteSetting> SiteSettings { get; set; } = null!;

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>()
                .HasIndex(u => u.Email)
                .IsUnique();

            modelBuilder.Entity<Cause>()
                .Property(c => c.TargetAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Cause>()
                .Property(c => c.RaisedAmount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Donation>()
                .Property(d => d.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PaymentTransaction>()
                .Property(p => p.Amount)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Donation>()
                .HasOne(d => d.User)
                .WithMany(u => u.Donations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<Donation>()
                .HasOne(d => d.Cause)
                .WithMany(c => c.Donations)
                .HasForeignKey(d => d.CauseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<PaymentTransaction>()
                .HasOne(p => p.Donation)
                .WithOne(d => d.PaymentTransaction)
                .HasForeignKey<PaymentTransaction>(p => p.DonationId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProgrammeInterest>()
                .HasOne(pi => pi.Programme)
                .WithMany(p => p.Interests)
                .HasForeignKey(pi => pi.ProgrammeId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ProgrammeInterest>()
                .HasOne(pi => pi.User)
                .WithMany(u => u.ProgrammeInterests)
                .HasForeignKey(pi => pi.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Query>()
                .HasOne(q => q.User)
                .WithMany(u => u.Queries)
                .HasForeignKey(q => q.UserId)
                .OnDelete(DeleteBehavior.SetNull);

            modelBuilder.Entity<QueryReply>()
                .HasOne(qr => qr.Query)
                .WithMany(q => q.Replies)
                .HasForeignKey(qr => qr.QueryId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
}
