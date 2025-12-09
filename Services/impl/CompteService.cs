using devoir.Models;
using devoir.Repositories;
using devoir.Services;
using System;
using System.Collections.Generic;
using System.Linq;

namespace devoir.Services.Impl 
{
    public class CompteService : ICompteService
    {
        
        private readonly ICompteRepository _repository;
        private const int PageSize = 5; 

        public CompteService(ICompteRepository repository)
        {
            _repository = repository;
        }

        public CompteDetailViewModel GetCompteDetails(
            string numeroCompte, 
            string filtre, 
            int page)
        {
            // 1. Récupération des données de base du compte
            var compte = _repository.GetByNumeroCompte(numeroCompte);
            
            if (compte == null)
            {
                return new CompteDetailViewModel { NumeroCompteRecherche = numeroCompte };
            }
            
            // 2. Récupération des transactions paginées et filtrées (logique de vue)
            var transactions = _repository.GetTransactionsPagedAndFiltered(numeroCompte, filtre, page, PageSize);
            
            // 3. Calcul de la pagination
            var totalCountForPagination = _repository.GetTotalTransactionCount(numeroCompte, filtre);
            var totalPages = (int)Math.Ceiling((double)totalCountForPagination / PageSize);

            // 4. Calcul des statistiques (nécessite potentiellement toutes les transactions non filtrées)
            var toutesLesTransactions = _repository.GetTransactionsPagedAndFiltered(numeroCompte, null, 1, int.MaxValue);
            var statistiques = CalculateStatistiques(toutesLesTransactions);

            // 5. Création et retour du ViewModel
            return new CompteDetailViewModel
            {
                Compte = compte,
                Statistiques = statistiques,
                Transactions = transactions,
                TotalPages = totalPages,
                CurrentPage = page,
                FiltreActif = filtre,
                NumeroCompteRecherche = numeroCompte
            };
        }

        private StatistiquesCompte CalculateStatistiques(IEnumerable<Transaction> toutesLesTransactions)
        {
            var stats = new StatistiquesCompte();
            
            stats.TotalDepots = toutesLesTransactions.Where(t => t.Type == "Dépôt").Sum(t => t.Montant);
            stats.TotalRetraits = toutesLesTransactions.Where(t => t.Type == "Retrait").Sum(t => t.Montant);
            stats.NombreTransactions = toutesLesTransactions.Count();
            stats.DerniereTransaction = toutesLesTransactions.OrderByDescending(t => t.Date).Select(t => t.Date).FirstOrDefault();

            return stats;
        }
    }
}