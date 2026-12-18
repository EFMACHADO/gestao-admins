using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using GestaoAdmins.Data;

namespace GestaoAdmins;

public class Program
{
    public static async Task Main(string[] args)
    {
        var builder = WebApplication.CreateBuilder(args);

        // Add services to the container.
        var connectionString = builder.Configuration.GetConnectionString("DefaultConnection") ?? throw new InvalidOperationException("Connection string 'DefaultConnection' not found.");
        builder.Services.AddDbContext<ApplicationDbContext>(options =>
            options.UseSqlite(connectionString));
        builder.Services.AddDatabaseDeveloperPageExceptionFilter();

        builder.Services.AddDefaultIdentity<IdentityUser>(options =>
            {
                options.SignIn.RequireConfirmedAccount = false;
            })
            .AddRoles<IdentityRole>()
            .AddEntityFrameworkStores<ApplicationDbContext>();
        builder.Services.AddControllersWithViews();

        var app = builder.Build();

        // Aplica as migrações e cria os dados iniciais ao iniciar a aplicação.
        using (var scope = app.Services.CreateScope())
        {
            var services = scope.ServiceProvider;
            var context = services.GetRequiredService<ApplicationDbContext>();
            await context.Database.MigrateAsync();

            var roleManager = services.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = services.GetRequiredService<UserManager<IdentityUser>>();

            if (!await roleManager.RoleExistsAsync("Admin"))
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
            }

            var administrador = await userManager.FindByEmailAsync("admin@exemplo.pt");
            if (administrador == null)
            {
                var palavraPasse = app.Configuration["AdminPassword"];
                if (string.IsNullOrWhiteSpace(palavraPasse))
                {
                    throw new InvalidOperationException(
                        "Configure a palavra-passe inicial com AdminPassword nos User Secrets.");
                }

                administrador = new IdentityUser
                {
                    UserName = "admin@exemplo.pt",
                    Email = "admin@exemplo.pt",
                    EmailConfirmed = true
                };

                var resultado = await userManager.CreateAsync(administrador, palavraPasse);
                if (!resultado.Succeeded)
                {
                    throw new InvalidOperationException(
                        "Não foi possível criar o administrador inicial: " +
                        string.Join(", ", resultado.Errors.Select(erro => erro.Description)));
                }
            }

            if (!await userManager.IsInRoleAsync(administrador, "Admin"))
            {
                await userManager.AddToRoleAsync(administrador, "Admin");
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
            // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
            app.UseHsts();
        }

        app.UseHttpsRedirection();
        app.UseRouting();

        app.UseAuthorization();

        app.MapStaticAssets();
        app.MapControllerRoute(
            name: "default",
            pattern: "{controller=Home}/{action=Index}/{id?}")
            .WithStaticAssets();
        app.MapRazorPages()
           .WithStaticAssets();

        app.Run();
    }
}
