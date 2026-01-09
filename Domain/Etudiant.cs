namespace Domain
{
    public class Etudiant
    {
        public int Id { get; set; }
        public string Matricule { get; set; } = null!;
        public string Nom { get; set; } = null!;
        public string Prenom { get; set; } = null!;

        public ICollection<Inscription>? Inscriptions { get; set; }
    }
}
