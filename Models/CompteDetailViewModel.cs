using System.Collections.Generic;

namespace devoir.Models
{
    public class CompteDetailViewModel
    {
        public Compte Compte { get; set; }
        public StatistiquesCompte Statistiques { get; set; }
        public IEnumerable<Transaction> Transactions { get; set; }
        
        public int TotalPages { get; set; }
        public int CurrentPage { get; set; }
        public string FiltreActif { get; set; }
        public string NumeroCompteRecherche { get; set; }
    }
}