namespace Domain
{
    public class Classe
    {
        public int Id { get; set; }
        public string Code { get; set; } = null!;
        public string Libelle { get; set; } = null!;

        public ICollection<Inscription>? Inscriptions { get; set; }
    }
}
