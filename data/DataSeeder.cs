using devoir.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace devoir.data
{
    public static class DataSeeder
    {
        public static void Seed(ApplicationDbContext context)
        {
            if (context.Comptes.Any())
            {
                return; 
            }

            var titulaire1 = new Titulaire { Nom = "Amadou Diallo" };
            var titulaire2 = new Titulaire { Nom = "Fatou Sow" };
            context.Titulaires.AddRange(titulaire1, titulaire2);

            var comptes = new List<Compte>
            {
                new Compte { NumeroCompte = "C00123456", Type = "Épargne", SoldeActuel = 1250000m, DateCreation = new DateTime(2023, 3, 15), Statut = "Bloqué", DateDeblocage = new DateTime(2025, 4, 15), Titulaire = titulaire1 },
                new Compte { NumeroCompte = "C00123457", Type = "Courant", SoldeActuel = 500000m, DateCreation = new DateTime(2024, 1, 1), Statut = "Actif", Titulaire = titulaire1 },
                new Compte { NumeroCompte = "C00123458", Type = "Épargne", SoldeActuel = 2000000m, DateCreation = new DateTime(2022, 11, 20), Statut = "Actif", Titulaire = titulaire2 },
                new Compte { NumeroCompte = "C00123459", Type = "Courant", SoldeActuel = 100000m, DateCreation = new DateTime(2025, 5, 1), Statut = "Actif", Titulaire = titulaire2 },
                new Compte { NumeroCompte = "C00123460", Type = "Épargne", SoldeActuel = 300000m, DateCreation = new DateTime(2025, 6, 10), Statut = "Actif", Titulaire = titulaire2 }
            };
            context.Comptes.AddRange(comptes);
            context.SaveChanges();

            var transactions = new List<Transaction>();
            
            transactions.AddRange(GenerateTransactions("C00123456", 15, context.Comptes.First(c => c.NumeroCompte == "C00123456").Id));
            transactions.AddRange(GenerateTransactions("C00123457", 5, context.Comptes.First(c => c.NumeroCompte == "C00123457").Id));
            transactions.AddRange(GenerateTransactions("C00123458", 5, context.Comptes.First(c => c.NumeroCompte == "C00123458").Id));

            context.Transactions.AddRange(transactions);
            context.SaveChanges();
        }
        
        private static List<Transaction> GenerateTransactions(string numeroCompte, int count, int compteId)
        {
            var transactions = new List<Transaction>();
            decimal solde = 750000m; 
            var rand = new Random();

            for (int i = 0; i < count; i++)
            {
                string type = (i % 3 == 0) ? "Retrait" : "Dépôt";
                decimal montant = rand.Next(50000, 300000);
                
                if (type == "Retrait")
                {
                    solde -= montant;
                }
                else
                {
                    solde += montant;
                }

                transactions.Add(new Transaction
                {
                    Date = DateTime.Now.AddDays(-i * 5),
                    Type = type,
                    Montant = montant,
                    SoldeApres = solde,
                    Description = $"{type} {i + 1}",
                    CompteId = compteId
                });
            }
            return transactions.OrderByDescending(t => t.Date).ToList(); 
        }
    }
}