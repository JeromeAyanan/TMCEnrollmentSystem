using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TMCEnrollmentSystem.Data;
using TMCEnrollmentSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
// CHANGE TO MYSQL:
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseMySql(
        builder.Configuration.GetConnectionString("DefaultConnection"),
        new MySqlServerVersion(new Version(8, 0, 0)) // Use your MySQL version
    ));

builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequiredLength = 6;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequireUppercase = false;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// Seed data
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    await SeedData.Initialize(services);
}

app.Run();

// Seed Data Class
public static class SeedData
{
    public static async Task Initialize(IServiceProvider serviceProvider)
    {
        var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
        var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        // Create roles
        string[] roleNames = { "Admin", "Student", "Instructor" };
        foreach (var roleName in roleNames)
        {
            if (!await roleManager.RoleExistsAsync(roleName))
            {
                await roleManager.CreateAsync(new IdentityRole(roleName));
            }
        }

        // Create admin user
        var adminEmail = "admin@tmc.edu";
        var adminUser = await userManager.FindByEmailAsync(adminEmail);
        if (adminUser == null)
        {
            var admin = new ApplicationUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                FullName = "System Administrator",
                RoleName = "Admin",
                StudentId = "ADMIN001",
                CreatedAt = DateTime.UtcNow
            };

            var result = await userManager.CreateAsync(admin, "Admin123!");
            if (result.Succeeded)
            {
                await userManager.AddToRoleAsync(admin, "Admin");
            }
        }

        // Seed sample courses and sections
        if (!context.Courses.Any())
        {
            var courses = new[]
            {
                new Course { Code = "BSIT", Title = "Bachelor of Science in Information Technology", YearLevel = 1 },
                new Course { Code = "BSCS", Title = "Bachelor of Science in Computer Science", YearLevel = 1 },
                new Course { Code = "BSIS", Title = "Bachelor of Science in Information Systems", YearLevel = 1 }
            };

            context.Courses.AddRange(courses);
            await context.SaveChangesAsync();

            var sections = new[]
            {
                new Section { Name = "BSIT-1A", CourseId = courses[0].Id },
                new Section { Name = "BSIT-1B", CourseId = courses[0].Id },
                new Section { Name = "BSCS-1A", CourseId = courses[1].Id },
                new Section { Name = "BSIS-1A", CourseId = courses[2].Id }
            };

            context.Sections.AddRange(sections);
            await context.SaveChangesAsync();
        }
    }
}