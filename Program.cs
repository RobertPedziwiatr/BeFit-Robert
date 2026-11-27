using BeFit.Data;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddControllersWithViews();
builder.Services.AddRazorPages();
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddDefaultIdentity<IdentityUser>(options =>
{
    options.SignIn.RequireConfirmedAccount = false; // Wersja dydaktyczna bez wysyłania e-maili.
    options.Password.RequiredLength = 8;
    options.Password.RequireDigit = true;
    options.Password.RequireUppercase = true;
    options.Password.RequireLowercase = true;
    options.Password.RequireNonAlphanumeric = false;
})
.AddRoles<IdentityRole>()
.AddEntityFrameworkStores<ApplicationDbContext>();
builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";
    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

var app = builder.Build();
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
    await db.Database.EnsureCreatedAsync(); // Pierwsze uruchomienie tworzy bazę dydaktyczną.
    var roles = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();
    if (!await roles.RoleExistsAsync("Administrator"))
        await roles.CreateAsync(new IdentityRole("Administrator"));

    // Automatyczne konto administratora TYLKO dla lokalnego środowiska Development.
    // Hasło jest losowane przy PIERWSZYM uruchomieniu i nigdy nie jest wpisane w repozytorium.
    if (app.Environment.IsDevelopment())
    {
        const string adminEmail = "admin@befit.local";
        var adminCredentialsPath = Path.Combine(app.Environment.ContentRootPath, "ADMIN_DANE_LOKALNE.txt");
        var users = scope.ServiceProvider.GetRequiredService<UserManager<IdentityUser>>();
        var admin = await users.FindByEmailAsync(adminEmail);

        if (admin is null)
        {
            // Losowe hasło zgodne z wymaganiami Identity (duża/mała litera, cyfra i znak).
            const string alphabet = "abcdefghijkmnopqrstuvwxyzABCDEFGHJKLMNPQRSTUVWXYZ23456789!@#$%";
            var password = "Aa1!" + new string(Enumerable.Range(0, 20)
                .Select(_ => alphabet[RandomNumberGenerator.GetInt32(alphabet.Length)]).ToArray());

            admin = new IdentityUser
            {
                UserName = adminEmail,
                Email = adminEmail,
                EmailConfirmed = true
            };
            var created = await users.CreateAsync(admin, password);
            if (!created.Succeeded)
                throw new InvalidOperationException("Nie udało się utworzyć administratora: " +
                    string.Join("; ", created.Errors.Select(e => e.Description)));

            var assigned = await users.AddToRoleAsync(admin, "Administrator");
            if (!assigned.Succeeded)
                throw new InvalidOperationException("Nie udało się nadać roli administratora: " +
                    string.Join("; ", assigned.Errors.Select(e => e.Description)));

            await File.WriteAllTextAsync(adminCredentialsPath,
                $"BEFIT - LOKALNE KONTO ADMINISTRATORA\n" +
                $"Adres e-mail: {adminEmail}\n" +
                $"Hasło: {password}\n\n" +
                "Ten plik zawiera poufne dane logowania. Nie przesyłaj go na GitHub.\n" +
                "Konto utworzono wyłącznie na potrzeby lokalnego projektu w środowisku Development.\n");
            app.Logger.LogInformation("Utworzono konto administratora {Email}. Dane logowania znajdują się w pliku {Path}",
                adminEmail, adminCredentialsPath);
        }
        else if (!await users.IsInRoleAsync(admin, "Administrator"))
        {
            var assigned = await users.AddToRoleAsync(admin, "Administrator");
            if (!assigned.Succeeded)
                throw new InvalidOperationException("Nie udało się nadać roli administratora: " +
                    string.Join("; ", assigned.Errors.Select(e => e.Description)));
        }
    }
}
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
app.MapControllerRoute(name: "default", pattern: "{controller=Home}/{action=Index}/{id?}");
app.MapRazorPages();
app.Run();
