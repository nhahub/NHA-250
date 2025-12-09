using Microsoft.EntityFrameworkCore;
using Place_App.Core.Domain;

namespace Place_App.Infrastructure.Data;

public class ApplicationDbContext : DbContext
{
    public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
        : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Workspace> Workspaces { get; set; }
    public DbSet<Amenity> Amenities { get; set; }
    public DbSet<ServiceOffer> ServiceOffers { get; set; }
    public DbSet<OfferPrice> OfferPrices { get; set; }
    public DbSet<WorkspaceAmenity> WorkspaceAmenities { get; set; }
    public DbSet<WorkspaceHour> WorkspaceHours { get; set; }
    public DbSet<WorkspaceImage> WorkspaceImages { get; set; }
    public DbSet<ListingType> ListingTypes { get; set; }
    public DbSet<WorkspaceCategory> WorkspaceCategories { get; set; }
    public DbSet<PlanType> PlanTypes { get; set; }
    public DbSet<Booking> Bookings { get; set; }
    public DbSet<Review> Reviews { get; set; }
    public DbSet<Payment> Payments { get; set; }
    public DbSet<Favorite> Favorites { get; set; }
    public DbSet<SiteSettings> SiteSettings { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId);
            entity.Property(e => e.UserId).ValueGeneratedOnAdd();
            entity.HasIndex(u => u.Email).IsUnique();
            entity.Property(e => e.FirstName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.LastName).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
            entity.Property(e => e.PasswordHash).IsRequired().HasMaxLength(256);
            entity.Property(e => e.PhoneNumber).IsRequired().HasMaxLength(20);
            entity.Property(e => e.Role).IsRequired().HasMaxLength(20);
            entity.Property(e => e.UserType).IsRequired().HasMaxLength(30);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");
        });

        // Workspace configuration
        modelBuilder.Entity<Workspace>(entity =>
        {
            entity.HasKey(e => e.WorkspaceId);
            entity.Property(e => e.WorkspaceId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Address).IsRequired().HasMaxLength(255);
            entity.Property(e => e.City).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Active");
            entity.Property(e => e.AvgRating).HasColumnType("decimal(2,1)");
            entity.Property(e => e.PrimaryImageUrl).HasMaxLength(500);
            entity.Property(e => e.Capacity).HasDefaultValue(1);
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(w => w.Owner)
                .WithMany(u => u.OwnedWorkspaces)
                .HasForeignKey(w => w.OwnerId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(w => w.ListingType)
                .WithMany(t => t.Workspaces)
                .HasForeignKey(w => w.ListingTypeId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(w => w.Category)
                .WithMany(c => c.Workspaces)
                .HasForeignKey(w => w.WorkspaceCategoryId)
                .OnDelete(DeleteBehavior.SetNull);

            entity.HasOne(w => w.PlanType)
                .WithMany(p => p.Workspaces)
                .HasForeignKey(w => w.PlanTypeId)
                .OnDelete(DeleteBehavior.SetNull);
        });

        // ListingType configuration
        modelBuilder.Entity<ListingType>(entity =>
        {
            entity.HasKey(e => e.ListingTypeId);
            entity.Property(e => e.ListingTypeId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(80);
            entity.Property(e => e.Description).HasMaxLength(255);
        });

        // WorkspaceCategory configuration
        modelBuilder.Entity<WorkspaceCategory>(entity =>
        {
            entity.HasKey(e => e.WorkspaceCategoryId);
            entity.Property(e => e.WorkspaceCategoryId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(80);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(80);
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.HeroImageUrl).HasMaxLength(500);
            entity.Property(e => e.IsFeatured).HasDefaultValue(false);
        });

        // PlanType configuration
        modelBuilder.Entity<PlanType>(entity =>
        {
            entity.HasKey(e => e.PlanTypeId);
            entity.Property(e => e.PlanTypeId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(80);
            entity.Property(e => e.Slug).IsRequired().HasMaxLength(80);
            entity.HasIndex(e => e.Slug).IsUnique();
            entity.Property(e => e.Description).HasMaxLength(255);
        });

        // WorkspaceImage configuration
        modelBuilder.Entity<WorkspaceImage>(entity =>
        {
            entity.HasKey(e => e.WorkspaceImageId);
            entity.Property(e => e.WorkspaceImageId).ValueGeneratedOnAdd();
            entity.Property(e => e.ImageUrl).IsRequired().HasMaxLength(500);
            entity.Property(e => e.IsPrimary).HasDefaultValue(false);

            entity.HasOne(img => img.Workspace)
                .WithMany(w => w.Images)
                .HasForeignKey(img => img.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Amenity configuration
        modelBuilder.Entity<Amenity>(entity =>
        {
            entity.HasKey(e => e.AmenityId);
            entity.Property(e => e.AmenityId).ValueGeneratedOnAdd();
            entity.Property(e => e.Name).IsRequired().HasMaxLength(50);
            entity.Property(e => e.IconUrl).HasMaxLength(255);
        });

        // ServiceOffer configuration
        modelBuilder.Entity<ServiceOffer>(entity =>
        {
            entity.HasKey(e => e.OfferId);
            entity.Property(e => e.OfferId).ValueGeneratedOnAdd();
            entity.Property(e => e.OfferName).IsRequired().HasMaxLength(100);
            entity.Property(e => e.ServiceType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Description).HasMaxLength(255);

            entity.HasOne(so => so.Workspace)
                .WithMany(w => w.ServiceOffers)
                .HasForeignKey(so => so.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // OfferPrice configuration
        modelBuilder.Entity<OfferPrice>(entity =>
        {
            entity.HasKey(e => e.PriceId);
            entity.Property(e => e.PriceId).ValueGeneratedOnAdd();
            entity.Property(e => e.PriceType).IsRequired().HasMaxLength(50);
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Description).HasMaxLength(255);
            entity.Property(e => e.MinPeople).HasDefaultValue(1);
            entity.Property(e => e.IsActive).HasDefaultValue(true);

            entity.HasOne(op => op.ServiceOffer)
                .WithMany(so => so.OfferPrices)
                .HasForeignKey(op => op.OfferId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // WorkspaceAmenity configuration
        modelBuilder.Entity<WorkspaceAmenity>(entity =>
        {
            entity.HasKey(e => e.WorkspaceAmenityId);
            entity.Property(e => e.WorkspaceAmenityId).ValueGeneratedOnAdd();

            entity.HasOne(wa => wa.Workspace)
                .WithMany(w => w.WorkspaceAmenities)
                .HasForeignKey(wa => wa.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(wa => wa.Amenity)
                .WithMany(a => a.WorkspaceAmenities)
                .HasForeignKey(wa => wa.AmenityId)
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent duplicate amenities for same workspace
            entity.HasIndex(wa => new { wa.WorkspaceId, wa.AmenityId }).IsUnique();
        });

        // WorkspaceHour configuration
        modelBuilder.Entity<WorkspaceHour>(entity =>
        {
            entity.HasKey(e => e.HourId);
            entity.Property(e => e.HourId).ValueGeneratedOnAdd();

            entity.HasOne(wh => wh.Workspace)
                .WithMany(w => w.WorkspaceHours)
                .HasForeignKey(wh => wh.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Booking configuration
        modelBuilder.Entity<Booking>(entity =>
        {
            entity.HasKey(e => e.BookingId);
            entity.Property(e => e.BookingId).ValueGeneratedOnAdd();
            entity.Property(e => e.TotalPrice).HasColumnType("decimal(10,2)");
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Pending");
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(b => b.User)
                .WithMany(u => u.Bookings)
                .HasForeignKey(b => b.UserId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.Workspace)
                .WithMany()
                .HasForeignKey(b => b.WorkspaceId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(b => b.OfferPrice)
                .WithMany(op => op.Bookings)
                .HasForeignKey(b => b.PriceId)
                .OnDelete(DeleteBehavior.Restrict)
                .IsRequired(false);
        });

        // Review configuration
        modelBuilder.Entity<Review>(entity =>
        {
            entity.HasKey(e => e.ReviewId);
            entity.Property(e => e.ReviewId).ValueGeneratedOnAdd();
            entity.Property(e => e.Rating).IsRequired();
            entity.Property(e => e.ReviewDate).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(r => r.Workspace)
                .WithMany(w => w.Reviews)
                .HasForeignKey(r => r.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(r => r.User)
                .WithMany(u => u.Reviews)
                .HasForeignKey(r => r.UserId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        // Payment configuration
        modelBuilder.Entity<Payment>(entity =>
        {
            entity.HasKey(e => e.PaymentId);
            entity.Property(e => e.PaymentId).ValueGeneratedOnAdd();
            entity.Property(e => e.Amount).HasColumnType("decimal(10,2)");
            entity.Property(e => e.PaymentMethod).IsRequired().HasMaxLength(50);
            entity.Property(e => e.TransactionId).IsRequired().HasMaxLength(100);
            entity.Property(e => e.Status).IsRequired().HasMaxLength(20).HasDefaultValue("Pending");
            entity.Property(e => e.PaymentDate).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(p => p.Booking)
                .WithOne(b => b.Payment)
                .HasForeignKey<Payment>(p => p.BookingId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // Favorite configuration
        modelBuilder.Entity<Favorite>(entity =>
        {
            entity.HasKey(e => e.FavoriteId);
            entity.Property(e => e.FavoriteId).ValueGeneratedOnAdd();
            entity.Property(e => e.CreatedAt).HasDefaultValueSql("GETUTCDATE()");

            entity.HasOne(f => f.User)
                .WithMany(u => u.Favorites)
                .HasForeignKey(f => f.UserId)
                .OnDelete(DeleteBehavior.Cascade);

            entity.HasOne(f => f.Workspace)
                .WithMany(w => w.Favorites)
                .HasForeignKey(f => f.WorkspaceId)
                .OnDelete(DeleteBehavior.Cascade);

            // Prevent duplicate favorites
            entity.HasIndex(f => new { f.UserId, f.WorkspaceId }).IsUnique();
        });

        // SiteSettings configuration
        modelBuilder.Entity<SiteSettings>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.SupportEmail).HasMaxLength(100);
            entity.Property(e => e.InfoEmail).HasMaxLength(100);
            entity.Property(e => e.PhoneNumber).HasMaxLength(20);
            entity.Property(e => e.Address).HasMaxLength(255);
            entity.Property(e => e.FacebookUrl).HasMaxLength(255);
            entity.Property(e => e.TwitterUrl).HasMaxLength(255);
            entity.Property(e => e.LinkedInUrl).HasMaxLength(255);
            entity.Property(e => e.InstagramUrl).HasMaxLength(255);
        });
    }
}

