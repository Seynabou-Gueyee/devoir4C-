using System;

namespace devoir.Models
{
    public class Transaction
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Type { get; set; } // "Dépôt" ou "Retrait"
        public decimal Montant { get; set; }
        public decimal SoldeApres { get; set; }
        public string Description { get; set; }
        
        public int CompteId { get; set; }
        public Compte Compte { get; set; }
    }
}