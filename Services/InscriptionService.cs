using Domain;
using Data;
using Microsoft.EntityFrameworkCore;

namespace Services
{
    public class InscriptionService
    {
        private readonly AppDbContext _ctx;

        public InscriptionService(AppDbContext ctx)
        {
            _ctx = ctx;
        }

        public IEnumerable<Classe> GetClasses() => _ctx.Classes.OrderBy(c => c.Code).ToList();
        public IEnumerable<Etudiant> GetEtudiants() => _ctx.Etudiants.OrderBy(e => e.Matricule).ToList();
        public IEnumerable<AnneeScolaire> GetAnnees() => _ctx.AnneesScolaires.OrderBy(a => a.Code).ToList();

        public void AddInscription(int etudiantId, int anneeId, int classeId, DateTime date, decimal montant)
        {
            var ins = new Inscription
            {
                EtudiantId = etudiantId,
                AnneeScolaireId = anneeId,
                ClasseId = classeId,
                Date = date,
                Montant = montant
            };

            _ctx.Inscriptions.Add(ins);
            _ctx.SaveChanges();
        }

        public IEnumerable<Inscription> GetInscriptionsByClasse(int classeId)
        {
            return _ctx.Inscriptions
                .Include(i => i.Etudiant)
                .Include(i => i.AnneeScolaire)
                .Include(i => i.Classe)
                .Where(i => i.ClasseId == classeId)
                .OrderBy(i => i.Date)
                .ToList();
        }
    }
}
