using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Models;

namespace NGO.Data
{
    public class NGOContext(DbContextOptions<NGOContext> options)
        : IdentityDbContext<ApplicationUser>(options)
    {
        public DbSet<DonationCause> DonationCauses => Set<DonationCause>();
        public DbSet<Donation> Donations => Set<Donation>();
        public DbSet<Ngo> Ngos => Set<Ngo>();
        public DbSet<Partner> Partners => Set<Partner>();
        public DbSet<NGO.Models.Program> Programs => Set<NGO.Models.Program>();
        public DbSet<ProgramRegistration> ProgramRegistrations => Set<ProgramRegistration>();
        public DbSet<GalleryItem> GalleryItems => Set<GalleryItem>();
        public DbSet<ContactQuery> ContactQueries => Set<ContactQuery>();
        public DbSet<FriendInvitation> FriendInvitations => Set<FriendInvitation>();
        public DbSet<SitePage> SitePages => Set<SitePage>();

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            // 1. DonationCause <-> Donation (1 : Many)
            builder.Entity<Donation>()
                .HasOne(d => d.DonationCause)
                .WithMany(c => c.Donations)
                .HasForeignKey(d => d.DonationCauseId)
                .OnDelete(DeleteBehavior.Restrict);

            // 2. ApplicationUser <-> Donation (1 : Many)
            builder.Entity<Donation>()
                .HasOne(d => d.User)
                .WithMany(u => u.Donations)
                .HasForeignKey(d => d.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            // Unique transaction reference index
            builder.Entity<Donation>()
                .HasIndex(d => d.TransactionReference)
                .IsUnique();

            // 3. Ngo <-> Program (1 : Many)
            builder.Entity<NGO.Models.Program>()
                .HasOne(p => p.Ngo)
                .WithMany(n => n.Programs)
                .HasForeignKey(p => p.NgoId)
                .OnDelete(DeleteBehavior.Restrict);

            // 4. ApplicationUser <-> ProgramRegistration (1 : Many)
            builder.Entity<ProgramRegistration>()
                .HasOne(pr => pr.User)
                .WithMany(u => u.ProgramRegistrations)
                .HasForeignKey(pr => pr.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            // 5. Program <-> ProgramRegistration (1 : Many)
            builder.Entity<ProgramRegistration>()
                .HasOne(pr => pr.Program)
                .WithMany(p => p.Registrations)
                .HasForeignKey(pr => pr.ProgramId)
                .OnDelete(DeleteBehavior.Restrict);

            // Prevent duplicate registration for the same user & program
            builder.Entity<ProgramRegistration>()
                .HasIndex(pr => new { pr.UserId, pr.ProgramId })
                .IsUnique();

            // 6. Program <-> GalleryItem (1 : Many, optional FK)
            builder.Entity<GalleryItem>()
                .HasOne(g => g.Program)
                .WithMany(p => p.GalleryItems)
                .HasForeignKey(g => g.ProgramId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // 7. ApplicationUser <-> ContactQuery (1 : Many, optional FK)
            builder.Entity<ContactQuery>()
                .HasOne(cq => cq.User)
                .WithMany(u => u.ContactQueries)
                .HasForeignKey(cq => cq.UserId)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.SetNull);

            // 8. ApplicationUser <-> FriendInvitation (1 : Many)
            builder.Entity<FriendInvitation>()
                .HasOne(fi => fi.SenderUser)
                .WithMany(u => u.SentInvitations)
                .HasForeignKey(fi => fi.SenderUserId)
                .OnDelete(DeleteBehavior.Cascade);

            // Page content slugs are unique so admin edits always resolve to one page
            builder.Entity<SitePage>()
                .HasIndex(page => page.Slug)
                .IsUnique();

            // Seed default DonationCauses
            builder.Entity<DonationCause>().HasData(
                new DonationCause { Id = 1, Name = "Children", Description = "Children welfare and protection initiatives.", IsActive = true },
                new DonationCause { Id = 2, Name = "Education", Description = "School supplies, scholarships, and learning programs.", IsActive = true },
                new DonationCause { Id = 3, Name = "Disabled", Description = "Support and accessibility for specially challenged individuals.", IsActive = true },
                new DonationCause { Id = 4, Name = "Woman", Description = "Women empowerment, safety, and skill development.", IsActive = true },
                new DonationCause { Id = 5, Name = "Youth", Description = "Career readiness, mentorship, and youth activities.", IsActive = true },
                new DonationCause { Id = 6, Name = "Elderly", Description = "Healthcare and elder care support.", IsActive = true }
            );


        }
    }
}