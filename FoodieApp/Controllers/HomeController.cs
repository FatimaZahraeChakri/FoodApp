using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FoodieApp.Models;
using System.Diagnostics;
using System.Threading.Tasks;
using System; 

namespace FoodieApp.Controllers
{
    public class HomeController : Controller
    {
        private readonly FoodieDbContext _context;

        public HomeController(FoodieDbContext context)
        {
            _context = context;
        }

        // 1. Affiche la page d'accueil avec les produits (Menu)
        public async Task<IActionResult> Index()
        {
            // Sécurité si la base est vide
            if (_context.Products == null)
            {
                return Problem("Entity set 'FoodieDbContext.Products' is null.");
            }

            // On récupère les produits ET la catégorie (pour les filtres Burger/Pizza)
            var produits = await _context.Products.Include(p => p.Category).ToListAsync();
            return View(produits);
        }

        // 2. Gère la Réservation (Déclenché par le bouton "Réserver")
        [HttpPost]
        [HttpPost]
        public async Task<IActionResult> BookTable(Booking booking)
        {
            if (ModelState.IsValid)
            {
                booking.CreateDate = DateTime.Now;
                _context.Bookings.Add(booking);
                await _context.SaveChangesAsync();

                // AJOUT : Message de succès
                TempData["BookingSuccess"] = "Votre table a été réservée avec succès !";

                return RedirectToAction("Index");
            }
            return RedirectToAction("Index");
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}