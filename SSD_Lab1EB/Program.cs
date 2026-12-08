using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using SSD_Lab1EB.Data;

namespace SSD_Lab1EB
{
    public class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Add services to the container.
            var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
            builder.Services.AddDbContext<ApplicationDbContext>(options =>
                options.UseSqlServer(connectionString));
            builder.Services.AddDatabaseDeveloperPageExceptionFilter();

            // Configure Identity to use ApplicationUser and support roles.
            builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
            {
                options.SignIn.RequireConfirmedAccount = true;

                // Account lockout policy
                options.Lockout.MaxFailedAccessAttempts = 5;
                options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(15);
                options.Lockout.AllowedForNewUsers = true;

                // PW policy
                options.Password.RequiredLength = 10;
            })
                .AddEntityFrameworkStores<ApplicationDbContext>()
                .AddDefaultTokenProviders()
                .AddDefaultUI();

            // Secure authentication cookie
            builder.Services.ConfigureApplicationCookie(options =>
            {
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });
            // Secure antiforgery cookie
            builder.Services.AddAntiforgery(options =>
            {
                options.Cookie.SecurePolicy = CookieSecurePolicy.Always;
            });

            builder.Services.AddControllersWithViews();

            // Configure HSTS
            builder.Services.AddHsts(options =>
            {
                options.MaxAge = TimeSpan.FromDays(365);
                options.IncludeSubDomains = true;
            });

            var app = builder.Build();
            // load seeded-user pw from User Secrets            
            var secrets = builder.Configuration.GetSection("Secrets").Get<AppSecrets>();
            if (secrets != null) { DbInitializer.SetAppSecrets(secrets); }


            // seed the DB with initial roles and users
            using (var scope = app.Services.CreateScope())
            {
                try
                {
                    int result = await DbInitializer.SeedUsersAndRoles(
                        scope.ServiceProvider);

                    if (result != 0)
                    {
                        throw new InvalidOperationException(
                            $"Database seeding failed with error code {result}.");
                    }
                }
                catch (Exception ex)
                {
                    app.Logger.LogError(ex, "Database seeding failed.");
                    throw;
                }
            }
            // Configure the HTTP request pipeline.
            if (app.Environment.IsDevelopment())
            {
                app.UseMigrationsEndPoint();
            }
            else
            {
                app.UseExceptionHandler("/Home/Error");
                // Enforce HSTS in non-development environments
                app.UseHsts();
            }

            // Security headers middleware
            app.Use(async (context, next) =>
            {
                // set HTTP response headers
                context.Response.Headers["Content-Security-Policy"] =
                    "default-src 'self'; style-src 'self' 'unsafe-inline'; " +
                    "img-src 'self' data:; frame-ancestors 'none'; " +
                    "object-src 'none'; base-uri 'self';";

                context.Response.Headers["X-Frame-Options"] = "DENY";
                context.Response.Headers["X-Content-Type-Options"] = "nosniff";
                context.Response.Headers["Referrer-Policy"] =
                    "strict-origin-when-cross-origin";

                // pass execution to next middleware component
                await next();
            });

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();
            app.MapRazorPages()
               .WithStaticAssets();

            await app.RunAsync();
        }
    }
}