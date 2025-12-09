using System;

namespace devoir.Models
{
    public class StatistiquesCompte
    {
        public decimal TotalDepots { get; set; }
        public decimal TotalRetraits { get; set; }
        public int NombreTransactions { get; set; }
        public DateTime? DerniereTransaction { get; set; }
    }
}