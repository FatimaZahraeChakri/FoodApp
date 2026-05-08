using FoodieApp.Models; // Important pour trouver ta BDD
using Microsoft.EntityFrameworkCore; // Important pour SQL Server

namespace FoodieApp
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // 1. Ajouter les services (Controllers + Vues)
            builder.Services.AddControllersWithViews();

            // 2. AJOUT CRUCIAL : Connecter la Base de Données
            // (Comme tu as fait un Scaffold, la connexion est déjà configurée dans FoodieDbContext.cs)
            builder.Services.AddDbContext<FoodieDbContext>();

            // 3. AJOUT CRUCIAL : Activer la mémoire pour le Panier (Session)
            builder.Services.AddDistributedMemoryCache();
            builder.Services.AddSession(options =>
            {
                options.IdleTimeout = TimeSpan.FromMinutes(30); 
                options.Cookie.HttpOnly = true;
                options.Cookie.IsEssential = true;
            });

            var app = builder.Build();

            
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            app.UseHttpsRedirection();
            app.UseStaticFiles();

            app.UseRouting();

            
            app.UseSession();

            app.UseAuthorization();

            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}");

            app.Run();
        }
    }
}