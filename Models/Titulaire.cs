namespace devoir.Models
{
    public class Titulaire
    {
        public int Id { get; set; } 
        public string Nom { get; set; }
        public ICollection<Compte> Comptes { get; set; }
    }
}