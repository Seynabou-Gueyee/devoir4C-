using devoir.data;
using devoir.Repositories;
using devoir.Services;
using devoir.Repositories.Impl; 
using devoir.Services.Impl;     
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.Hosting;

var builder = WebApplication.CreateBuilder(args);

// Configuration DB
builder.Services.AddDbContext<ApplicationDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

// Injection de Dépendances
builder.Services.AddScoped<ICompteRepository, CompteRepository>();
builder.Services.AddScoped<ICompteService, CompteService>();

builder.Services.AddControllersWithViews();

var app = builder.Build();

// Exécution du Seeder
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var context = services.GetRequiredService<ApplicationDbContext>();
    context.Database.Migrate(); 
    DataSeeder.Seed(context);
}

// Configuration du pipeline
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

// Définition de la page de détails comme page d'accueil par défaut
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Compte}/{action=Detail}/{id?}");

app.Run();