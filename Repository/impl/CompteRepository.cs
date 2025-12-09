using devoir.data;
using devoir.Models;
using devoir.Repositories;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Collections.Generic;

namespace devoir.Repositories.Impl 
{
    public class CompteRepository : ICompteRepository
    {
        private readonly ApplicationDbContext _context;

        public CompteRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public Compte GetByNumeroCompte(string numeroCompte)
        {
            return _context.Comptes
                           .Include(c => c.Titulaire)
                           .FirstOrDefault(c => c.NumeroCompte == numeroCompte);
        }

        public IEnumerable<Transaction> GetTransactionsPagedAndFiltered(
            string numeroCompte, 
            string typeFiltre, 
            int pageIndex, 
            int pageSize)
        {
            IQueryable<Transaction> query = _context.Transactions
                                                    .Where(t => t.Compte.NumeroCompte == numeroCompte);
            
            if (!string.IsNullOrEmpty(typeFiltre))
            {
                query = query.Where(t => t.Type == typeFiltre);
            }

            query = query.OrderByDescending(t => t.Date);

            return query.Skip((pageIndex - 1) * pageSize)
                        .Take(pageSize)
                        .ToList();
        }

        public int GetTotalTransactionCount(string numeroCompte, string typeFiltre)
        {
            IQueryable<Transaction> query = _context.Transactions
                                                    .Where(t => t.Compte.NumeroCompte == numeroCompte);

            if (!string.IsNullOrEmpty(typeFiltre))
            {
                query = query.Where(t => t.Type == typeFiltre);
            }

            return query.Count();
        }
    }
}