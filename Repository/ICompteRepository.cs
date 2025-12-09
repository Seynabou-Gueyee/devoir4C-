using devoir.Models;
using System.Collections.Generic;

namespace devoir.Repositories
{
    public interface ICompteRepository
    {
        Compte GetByNumeroCompte(string numeroCompte);
        IEnumerable<Transaction> GetTransactionsPagedAndFiltered(string numeroCompte, string typeFiltre, int pageIndex, int pageSize);
        int GetTotalTransactionCount(string numeroCompte, string typeFiltre);
    }
}