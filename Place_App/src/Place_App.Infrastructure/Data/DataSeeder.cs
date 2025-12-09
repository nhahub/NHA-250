using Place_App.Core.Constants;
using Place_App.Core.Domain;

namespace Place_App.Infrastructure.Data;

public static class DataSeeder
{
    public static void SeedData(ApplicationDbContext context)
    {
        // Seed ListingTypes
        if (!context.ListingTypes.Any())
        {
            context.ListingTypes.AddRange(
                new ListingType { Name = "Co-working Space", Description = "Shared workspace with desks and common areas" },
                new ListingType { Name = "Meeting Room", Description = "Private room for meetings and conferences" },
                new ListingType { Name = "Private Office", Description = "Dedicated private office space" },
                new ListingType { Name = "Event Space", Description = "Large space for events and gatherings" }
            );
            context.SaveChanges();
        }

        // Seed WorkspaceCategories
        if (!context.WorkspaceCategories.Any())
        {
            context.WorkspaceCategories.AddRange(
                new WorkspaceCategory 
                { 
                    Name = "Creative Studios", 
                    Slug = "creative-studios", 
                    Description = "Perfect for artists, designers, and creative professionals",
                    IsFeatured = true,
                    HeroImageUrl = "/images/categories/creative.jpg"
                },
                new WorkspaceCategory 
                { 
                    Name = "Tech Hubs", 
                    Slug = "tech-hubs", 
                    Description = "Modern spaces for tech startups and developers",
                    IsFeatured = true,
                    HeroImageUrl = "/images/categories/tech.jpg"
                },
                new WorkspaceCategory 
                { 
                    Name = "Business Centers", 
                    Slug = "business-centers", 
                    Description = "Professional spaces for business meetings",
                    IsFeatured = true,
                    HeroImageUrl = "/images/categories/business.jpg"
                },
                new WorkspaceCategory 
                { 
                    Name = "Quiet Zones", 
                    Slug = "quiet-zones", 
                    Description = "Silent workspaces for focused work",
                    IsFeatured = false,
                    HeroImageUrl = "/images/categories/quiet.jpg"
                }
            );
            context.SaveChanges();
        }

        // Seed PlanTypes
        if (!context.PlanTypes.Any())
        {
            context.PlanTypes.AddRange(
                new PlanType { Name = "Hourly", Slug = "hourly", Description = "Pay by the hour" },
                new PlanType { Name = "Daily", Slug = "daily", Description = "Full day access" },
                new PlanType { Name = "Weekly", Slug = "weekly", Description = "Weekly membership" },
                new PlanType { Name = "Monthly", Slug = "monthly", Description = "Monthly membership" }
            );
            context.SaveChanges();
        }

        // Seed Amenities
        if (!context.Amenities.Any())
        {
            context.Amenities.AddRange(
                new Amenity { Name = "WiFi", IconUrl = "bi-wifi" },
                new Amenity { Name = "Coffee", IconUrl = "bi-cup-hot" },
                new Amenity { Name = "Parking", IconUrl = "bi-p-circle" },
                new Amenity { Name = "Printer", IconUrl = "bi-printer" },
                new Amenity { Name = "Meeting Rooms", IconUrl = "bi-people" },
                new Amenity { Name = "Kitchen", IconUrl = "bi-egg-fried" },
                new Amenity { Name = "Air Conditioning", IconUrl = "bi-snow" },
                new Amenity { Name = "24/7 Access", IconUrl = "bi-clock" }
            );
            context.SaveChanges();
        }

        // Seed Default Admin User
        if (!context.Users.Any(u => u.Email == "admin@placeapp.com"))
        {
            var adminUser = new User
            {
                FirstName = "Admin",
                LastName = "User",
                Email = "admin@placeapp.com",
                PasswordHash = BCrypt.Net.BCrypt.HashPassword("Admin@123"),
                PhoneNumber = "1234567890",
                Role = UserRoles.Admin,
                UserType = UserTypes.Business,
                CreatedAt = DateTime.UtcNow
            };
            context.Users.Add(adminUser);
            context.SaveChanges();
        }

        // Seed SiteSettings
        if (!context.SiteSettings.Any())
        {
            context.SiteSettings.Add(new SiteSettings
            {
                SupportEmail = "support@placeapp.com",
                InfoEmail = "info@placeapp.com",
                PhoneNumber = "+1 (555) 123-4567",
                Address = "123 Main Street, City, Country",
                FacebookUrl = "https://facebook.com/placeapp",
                TwitterUrl = "https://twitter.com/placeapp",
                LinkedInUrl = "https://linkedin.com/company/placeapp",
                InstagramUrl = "https://instagram.com/placeapp"
            });
            context.SaveChanges();
        }
    }
}

