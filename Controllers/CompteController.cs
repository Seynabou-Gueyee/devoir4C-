using Microsoft.AspNetCore.Mvc;
using devoir.Services;
using devoir.Models;

namespace devoir.Controllers
{
    public class CompteController : Controller
    {
        private readonly ICompteService _compteService;

        public CompteController(ICompteService compteService)
        {
            _compteService = compteService; 
        }

        [HttpGet]
        public IActionResult Detail(string numeroCompte, string filtre, int page = 1)
        {
            // Gère l'affichage initial (champ de recherche seulement)
            if (string.IsNullOrEmpty(numeroCompte))
            {
                return View(); 
            }

            var viewModel = _compteService.GetCompteDetails(numeroCompte, filtre, page);

            if (viewModel.Compte == null)
            {
                TempData["ErrorMessage"] = $"Le compte {numeroCompte} n'a pas été trouvé.";
                return View(new CompteDetailViewModel 
                { 
                    NumeroCompteRecherche = numeroCompte 
                });
            }

            return View(viewModel);
        }
    }
}