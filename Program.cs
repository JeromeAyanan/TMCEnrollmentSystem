using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TMCEnrollmentSystem;
using TMCEnrollmentSystem.Models;

var builder = WebApplication.CreateBuilder(args);

// Services
builder.Services.AddControllersWithViews();

// MySQL / Pomelo
var conn = builder.Configuration.GetConnectionString("DefaultConnection");
builder.Services.AddDbContext<EnrollmentDb>(options =>
    options.UseMySql(conn, ServerVersion.AutoDetect(conn))
);

// Identity
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.Password.RequireDigit = false;
    options.Password.RequireLowercase = false;
    options.Password.RequireUppercase = false;
    options.Password.RequireNonAlphanumeric = false;
    options.Password.RequiredLength = 4;
    options.SignIn.RequireConfirmedAccount = false;
})
    .AddEntityFrameworkStores<EnrollmentDb>()
    .AddDefaultTokenProviders();

var app = builder.Build();

// Middleware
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

// Routes
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}"
);

// Seed roles & admin/instructor
await SeedRolesAndAdminAsync(app);

app.Run();

async Task SeedRolesAndAdminAsync(WebApplication app)
{
    using var scope = app.Services.CreateScope();
    var services = scope.ServiceProvider;
    var userManager = services.GetRequiredService<UserManager<ApplicationUser>>();
    var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
    var db = services.GetRequiredService<EnrollmentDb>();

    try
    {
        // ensure database & migrations applied (for dev)
        await db.Database.MigrateAsync();

        string[] roles = new[] { "Admin", "Instructor", "User" };
        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
                await roleManager.CreateAsync(new IdentityRole(role));
        }

        // Admin
        var adminEmail = "admin@tmc.edu.ph";
        if (await userManager.FindByEmailAsync(adminEmail) == null)
        {
            var admin = new ApplicationUser
            {
                UserName = "admin",
                Email = adminEmail,
                EmailConfirmed = true,
                RoleName = "Admin",
                UserId = "ADM-001",
                FullName = "System Administrator",
                CreatedAt = DateTime.UtcNow
            };
            var res = await userManager.CreateAsync(admin, "admin123");
            if (res.Succeeded) await userManager.AddToRoleAsync(admin, "Admin");
        }

        // Instructor
        var instEmail = "instructor@tmc.edu.ph";
        if (await userManager.FindByEmailAsync(instEmail) == null)
        {
            var inst = new ApplicationUser
            {
                UserName = "instructor",
                Email = instEmail,
                EmailConfirmed = true,
                RoleName = "Instructor",
                UserId = "INS-001",
                FullName = "Sample Instructor",
                CreatedAt = DateTime.UtcNow
            };
            var res = await userManager.CreateAsync(inst, "instructor123");
            if (res.Succeeded) await userManager.AddToRoleAsync(inst, "Instructor");
        }
    }
    catch (Exception ex)
    {
        Console.WriteLine($"Seeding error: {ex.Message}");
    }
}
