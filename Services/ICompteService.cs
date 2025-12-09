using devoir.Models;

namespace devoir.Services
{
    public interface ICompteService
    {
        CompteDetailViewModel GetCompteDetails(string numeroCompte, string filtre, int page);
    }
}