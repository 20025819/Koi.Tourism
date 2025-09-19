using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Koi.Tourism.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Koi.Tourism.Data
{
    public static class Seed
    {
        public static async Task RunAsync(IServiceProvider services)
        {
            var ctx = services.GetRequiredService<AppDbContext>();
            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();

            await ctx.Database.MigrateAsync();

            // 1) Roles
            string[] roles = { "Admin", "Agency", "Tourist", "Guide" };
            foreach (var r in roles)
                if (!await roleManager.RoleExistsAsync(r))
                    await roleManager.CreateAsync(new IdentityRole(r));

            // 2) Admin user
            var adminEmail = "admin@koi.tourism";
            var admin = await userManager.Users.FirstOrDefaultAsync(u => u.Email == adminEmail);
            if (admin == null)
            {
                admin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    FullName = "KOI Admin",
                    EmailConfirmed = true
                };

                var result = await userManager.CreateAsync(admin, "Pass@123");
                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(admin, "Admin");
                    await userManager.AddToRoleAsync(admin, "Agency");
                }
                else
                {
                    throw new Exception("Failed to create admin user: " +
                        string.Join(", ", result.Errors.Select(e => e.Description)));
                }
            }

            // 3) Categories (your chosen names)
            var catAdventure = await EnsureCategory(ctx, "Landmarks");
            var catCulture = await EnsureCategory(ctx, "Parks");
            var catNature = await EnsureCategory(ctx, "Wildlife");
            var catBeach = await EnsureCategory(ctx, "Beaches");
            await ctx.SaveChangesAsync();

            // 4) Agency owned by admin
            var agency = await ctx.Agencies.FirstOrDefaultAsync(a => a.OwnerUserId == admin.Id);
            if (agency == null)
            {
                agency = new Agency
                {
                    Name = "KOI Travel Collective",
                    Description = "Trusted multi-region operator. Licensed guides, insured vehicles, 24/7 support.",
                    OwnerUserId = admin.Id,
                    LogoUrl = null,
                    Services = "City tours, adventure trips, cruises, custom itineraries",
                    GuideBio = "Team of IATA-certified guides with 10+ years experience",
                    Phone = "+61 2 0000 0000"
                };
                ctx.Agencies.Add(agency);
                await ctx.SaveChangesAsync();
            }

            // 5) Packages – seed only if empty
            if (!ctx.TourPackages.Any())
            {
                var pkgs = new List<TourPackage>
                {
                    // --- Old demo packages (kept) ---
                    P("City Skylines Tour", "Modern city highlights, viewpoints and night lights.", 3, 15, 199, catCulture, agency.AgencyId,
                        "https://images.unsplash.com/photo-1505761671935-60b3a7427bad?auto=format&fit=crop&w=1600&q=80"),
                    P("Alpine Ridge Trail", "Fresh air hikes, scenic ridgelines and picnic stops.", 5, 12, 249, catNature, agency.AgencyId,
                        "https://images.unsplash.com/photo-1501785888041-af3ef285b470?auto=format&fit=crop&w=1600&q=80"),
                    P("Azure Coast Getaway", "Crystal water coves, coastal cafés and sunset bays.", 4, 20, 179, catBeach, agency.AgencyId,
                        "https://images.unsplash.com/photo-1507525428034-b723cf961d3e?auto=format&fit=crop&w=1600&q=80"),
                    P("Golden Dunes Safari", "4x4 dune rides, desert vistas and starry skies.", 2, 30, 150, catAdventure, agency.AgencyId,
                        "https://images.unsplash.com/photo-1500530855697-b586d89ba3ee?auto=format&fit=crop&w=1600&q=80"),
                    P("Summit Quest", "Mountain paths, alpine lakes and sunrise viewpoints.", 6, 10, 399, catAdventure, agency.AgencyId,
                        "https://images.unsplash.com/photo-1500043357865-c6b8827edf5a?auto=format&fit=crop&w=1600&q=80"),
                    P("Tropical Isle Escape", "Island hopping, snorkeling reefs and beach hammocks.", 5, 18, 299, catBeach, agency.AgencyId,
                        "https://images.unsplash.com/photo-1493558103817-58b2924bce98?auto=format&fit=crop&w=1600&q=80"),
                    P("Old Town Heritage Walk", "Historic streets, marketplaces and local stories.", 3, 25, 129, catCulture, agency.AgencyId,
                        "https://images.unsplash.com/photo-1528909514045-2fa4ac7a08ba?auto=format&fit=crop&w=1600&q=80"),
                    P("Emerald Forest Trek", "Waterfalls, fern valleys and wildlife spotting.", 7, 12, 349, catNature, agency.AgencyId,
                        "https://images.unsplash.com/photo-1469474968028-56623f02e42e?auto=format&fit=crop&w=1600&q=80"),

                    // --- Sydney packages (local images in wwwroot/images) ---
                    P("Sydney Opera House Guided", "Iconic architecture, harbour views, and a backstage peek.",
                        1, 25, 79, catAdventure, agency.AgencyId, "/images/opera-house.jpg"),

                    P("Harbour Bridge Climb (Daylight)", "Climb the arch for a 360° harbour panorama.",
                        1, 30, 59, catAdventure, agency.AgencyId, "/images/harbour-bridge.jpg"),

                    P("Darling Harbour Discovery", "Entertainment precinct with waterfront dining and attractions.",
                        1, 30, 49, catCulture, agency.AgencyId, "/images/darling-harbour.jpg"),

                    P("Bondi to Coogee Coastal Walk", "Clifftop walk with beaches, rock pools and cafés.",
                        1, 18, 49, catBeach, agency.AgencyId, "/images/bondi-t-coogee.jpg"),

                    P("Bondi Beach Experience", "Surf class or chill at Sydney’s most famous beach.",
                        1, 40, 29, catBeach, agency.AgencyId, "/images/bondi-beach.jpg"),

                    P("Manly Beach Ferry & Promenade", "Scenic ferry ride and beachside strolls at Manly.",
                        1, 40, 39, catBeach, agency.AgencyId, "/images/manly-beach.jpg"),

                    P("Taronga Zoo Sydney", "See Australian wildlife with epic harbour views.",
                        1, 35, 45, catNature, agency.AgencyId, "/images/taronga-zoo.jpg"),

                    P("The Rocks Heritage Walk", "Historic laneways, pubs and weekend markets.",
                        1, 20, 20, catAdventure, agency.AgencyId, "/images/the-rocks.jpg"),

                    P("Luna Park Sydney Fun Day", "Retro amusement park rides by the harbour.",
                        1, 40, 60, catCulture, agency.AgencyId, "/images/luna-park.jpeg"),

                    P("SEA LIFE Sydney Aquarium", "Explore marine life and underwater tunnels.",
                        1, 40, 55, catNature, agency.AgencyId, "/images/sea-life-sydney.jpg"),

                    P("Sydney Tower Eye", "Panoramic city views from the observation deck.",
                        1, 25, 50, catAdventure, agency.AgencyId, "/images/sydney-tower-eye.jpg"),

                    P("Royal Botanic Garden Stroll", "Peaceful gardens with harbour backdrops.",
                        1, 25, 15, catCulture, agency.AgencyId, "/images/royal-botanic-garden.jpg"),

                    P("Queen Victoria Building", "Heritage shopping arcade and Romanesque architecture.",
                        1, 20, 15, catCulture, agency.AgencyId, "/images/queen-victoria-building.jpg"),

                    P("Barangaroo Reserve Sunset", "Harbour headland park with native landscaping.",
                        1, 25, 15, catCulture, agency.AgencyId, "/images/barangaroo-reserve.jpg"),

                    P("Art Gallery of NSW Highlights", "Australian and international art collections.",
                        1, 20, 0, catCulture, agency.AgencyId, "/images/art-gallery-nsw.jpg"),

                    // If you keep the space in this filename, we URL-encode it:
                   
                };

                ctx.TourPackages.AddRange(pkgs);
                await ctx.SaveChangesAsync();

                // Slots
                var now = DateTime.UtcNow.Date;
                foreach (var p in pkgs)
                {
                    ctx.TourSlots.AddRange(
                        new TourSlot { TourPackageId = p.TourPackageId, StartDate = now.AddDays(14), EndDate = now.AddDays(14 + p.DurationDays), Capacity = p.GroupSizeLimit, Price = p.BasePrice },
                        new TourSlot { TourPackageId = p.TourPackageId, StartDate = now.AddDays(42), EndDate = now.AddDays(42 + p.DurationDays), Capacity = p.GroupSizeLimit, Price = p.BasePrice }
                    );
                }

                await ctx.SaveChangesAsync();
            }
        }

        // Helpers
        private static async Task<Category> EnsureCategory(AppDbContext ctx, string name)
        {
            var exists = await ctx.Categories.FirstOrDefaultAsync(c => c.Name == name);
            if (exists != null) return exists;
            var c = new Category { Name = name };
            ctx.Categories.Add(c);
            return c;
        }

        private static TourPackage P(
            string title, string desc, int days, int group, decimal price,
            Category cat, int agencyId, string coverUrl, string? galleryUrl = null)
        {
            var pkg = new TourPackage
            {
                Title = title,
                Description = desc,
                DurationDays = days,
                GroupSizeLimit = group,
                BasePrice = price,
                Category = cat,
                AgencyId = agencyId,
                Images = new List<PackageImage>()
            };

            if (!string.IsNullOrWhiteSpace(coverUrl))
                pkg.Images.Add(new PackageImage { Url = coverUrl });
            if (!string.IsNullOrWhiteSpace(galleryUrl))
                pkg.Images.Add(new PackageImage { Url = galleryUrl });

            return pkg;
        }
    }
}
