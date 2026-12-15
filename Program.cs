using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using NGO.Data;
using NGO.Services;

namespace NGO;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);
        var connectionString = builder.Configuration.GetConnectionString("NGOContext")
            ?? throw new InvalidOperationException("Connection string 'NGOContext' not found.");

        builder.Services.AddDbContext<NGOContext>(options => options.UseSqlServer(connectionString));
        builder.Services.AddDefaultIdentity<ApplicationUser>(options =>
        {
            options.SignIn.RequireConfirmedAccount = false;
            options.Password.RequiredLength = 6;
            options.Password.RequireUppercase = true;
            options.Lockout.MaxFailedAccessAttempts = 5;
            options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
            options.User.RequireUniqueEmail = true;
        })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<NGOContext>();
        builder.Services.AddAuthorization(options => options.AddPolicy("RegularUser", policy =>
            policy.RequireAssertion(context =>
                context.User.IsInRole("User") && !context.User.IsInRole("Admin"))));
        builder.Services.ConfigureApplicationCookie(options =>
        {
            options.Cookie.HttpOnly = true;
            options.Cookie.SameSite = SameSiteMode.Lax;
            options.Cookie.SecurePolicy = builder.Environment.IsDevelopment()
                ? CookieSecurePolicy.SameAsRequest
                : CookieSecurePolicy.Always;
            options.SlidingExpiration = true;
        });
        builder.Services.AddControllersWithViews();
        builder.Services.AddScoped<ImageStorage>();
        builder.Services.Configure<EmailOptions>(builder.Configuration.GetSection(EmailOptions.SectionName));
        builder.Services.AddScoped<ITransactionalEmailSender, TransactionalEmailSender>();
        builder.Services.AddScoped<InvitationDirectory>();

        var app = builder.Build();
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var db = services.GetRequiredService<NGOContext>();
            if (app.Environment.IsDevelopment())
            {
                await db.Database.MigrateAsync();
            }

            if (!await db.Ngos.AnyAsync())
            {
                db.Ngos.AddRange(
                    new NGO.Models.Ngo
                    {
                        Name = "Community Learning Network",
                        FocusArea = "Education",
                        Description = "Supports children and families with learning materials, tutoring, and school access.",
                        Address = "Community centre",
                        IsActive = true
                    },
                    new NGO.Models.Ngo
                    {
                        Name = "Healthy Neighbourhoods Foundation",
                        FocusArea = "Health care",
                        Description = "Connects local families with basic health, wellbeing, and support programs.",
                        Address = "Community health centre",
                        IsActive = true
                    });
                await db.SaveChangesAsync();
            }

            if (!await db.Partners.AnyAsync())
            {
                db.Partners.AddRange(
                    new NGO.Models.Partner
                    {
                        CompanyName = "Community Support Co.",
                        ContributionSummary = "Helps provide supplies for local education programs.",
                        IsFeatured = true
                    },
                    new NGO.Models.Partner
                    {
                        CompanyName = "Good Neighbour Fund",
                        ContributionSummary = "Supports community health and wellbeing activities.",
                        IsFeatured = true
                    });
                await db.SaveChangesAsync();
            }

            if (!await db.Programs.AnyAsync())
            {
                var ngoIds = await db.Ngos.Where(ngo => ngo.IsActive).OrderBy(ngo => ngo.Id)
                    .Select(ngo => ngo.Id).Take(2).ToListAsync();
                if (ngoIds.Count > 0)
                {
                    db.Programs.AddRange(
                        new NGO.Models.Program
                        {
                            Title = "Back to School Support",
                            Category = "Education",
                            Description = "A community program providing learning supplies and mentoring for children.",
                            ScheduleDate = DateTime.UtcNow.AddDays(14),
                            Location = "Community centre",
                            Status = "Upcoming",
                            NgoId = ngoIds[0]
                        },
                        new NGO.Models.Program
                        {
                            Title = "Healthy Families Day",
                            Category = "Health Care",
                            Description = "A local day of family wellbeing activities and health information.",
                            ScheduleDate = DateTime.UtcNow.AddDays(30),
                            Location = "Neighbourhood hall",
                            Status = "Upcoming",
                            NgoId = ngoIds[^1]
                        },
                        new NGO.Models.Program
                        {
                            Title = "Special Needs Learning Day",
                            Category = "Privileged Children",
                            Description = "A supported learning and play day for specially challenged children and their families.",
                            ScheduleDate = DateTime.UtcNow.AddDays(45),
                            Location = "Community learning centre",
                            Status = "Upcoming",
                            NgoId = ngoIds[0]
                        });
                    await db.SaveChangesAsync();
                }
            }

            if (!await db.SitePages.AnyAsync())
            {
                db.SitePages.AddRange(SitePageSeed.Create());
                await db.SaveChangesAsync();
            }

            await DemoContent.EnsureAsync(db);

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            foreach (var roleName in new[] { "Admin", "User" })
            {
                if (await roleManager.FindByNameAsync(roleName) is null)
                {
                    var roleResult = await roleManager.CreateAsync(new IdentityRole(roleName));
                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException($"Unable to create the {roleName} role: {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
                    }
                }
            }

            var adminEmail = builder.Configuration["BootstrapAdmin:Email"];
            if (!string.IsNullOrWhiteSpace(adminEmail))
            {
                var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
                var adminUser = await userManager.FindByEmailAsync(adminEmail);
                if (adminUser is null)
                {
                    var adminPassword = builder.Configuration["BootstrapAdmin:Password"];
                    if (string.IsNullOrWhiteSpace(adminPassword))
                    {
                        throw new InvalidOperationException("BootstrapAdmin:Password must be set when BootstrapAdmin:Email does not already belong to a user.");
                    }

                    adminUser = new ApplicationUser
                    {
                        UserName = adminEmail,
                        Email = adminEmail,
                        EmailConfirmed = true,
                        FullName = "Site administrator"
                    };
                    var createResult = await userManager.CreateAsync(adminUser, adminPassword);
                    if (!createResult.Succeeded)
                    {
                        throw new InvalidOperationException($"Unable to create the configured administrator: {string.Join("; ", createResult.Errors.Select(error => error.Description))}");
                    }
                }

                if (!await userManager.IsInRoleAsync(adminUser, "Admin"))
                {
                    var roleResult = await userManager.AddToRoleAsync(adminUser, "Admin");
                    if (!roleResult.Succeeded)
                    {
                        throw new InvalidOperationException($"Unable to assign the Admin role: {string.Join("; ", roleResult.Errors.Select(error => error.Description))}");
                    }
                }
            }
        }

        if (!app.Environment.IsDevelopment())
        {
            app.UseExceptionHandler("/Home/Error");
            app.UseHsts();
        }

        app.UseStatusCodePagesWithReExecute("/Home/Error", "?statusCode={0}");
        app.UseHttpsRedirection();
        app.UseRouting();
        app.UseAuthentication();
        app.UseAuthorization();
        app.MapStaticAssets();
        app.MapRazorPages();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();

        app.Run();
    }
}
