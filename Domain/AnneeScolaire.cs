namespace Domain
{
    public enum Statut
    {
        EnCours,
        Cloture
    }

    public class AnneeScolaire
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Libelle { get; set; } = null!;

        // uni-directional: AnneeScolaire -> Statut (enum)
        public Statut Statut { get; set; }

        public ICollection<Inscription>? Inscriptions { get; set; }
    }
}
