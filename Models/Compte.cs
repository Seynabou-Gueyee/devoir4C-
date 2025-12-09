using System;
using System.Collections.Generic;

namespace devoir.Models
{
    public class Compte
    {
        public int Id { get; set; } 
        public string NumeroCompte { get; set; } 
        public string Type { get; set; }
        public decimal SoldeActuel { get; set; }
        public DateTime DateCreation { get; set; }
        public string Statut { get; set; } 
        public DateTime? DateDeblocage { get; set; }
        
        public int TitulaireId { get; set; }
        public Titulaire Titulaire { get; set; }
        public ICollection<Transaction> Transactions { get; set; }
    }
}