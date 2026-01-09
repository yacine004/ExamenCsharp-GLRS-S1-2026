using Domain;

namespace Data
{
    public static class SeedData
    {
        public static void EnsureSeeded(AppDbContext ctx)
        {
            if (ctx.Etudiants.Any()) return;

            var et1 = new Etudiant { Matricule = "E001", Nom = "BA", Prenom = "Yacine" };
            var et2 = new Etudiant { Matricule = "E002", Nom = "Diop", Prenom = "Sophie" };
            var et3 = new Etudiant { Matricule = "E003", Nom = "Mbaye", Prenom = "khady" };

            ctx.Etudiants.AddRange(et1, et2, et3);

            var a1 = new AnneeScolaire { Code = "2024/2025", Libelle = "2024-2025", Statut = Domain.Statut.EnCours };
            var a2 = new AnneeScolaire { Code = "2023/2024", Libelle = "2023-2024", Statut = Domain.Statut.Cloture };

            ctx.AnneesScolaires.AddRange(a1, a2);

            var c1 = new Classe { Code = "A1", Libelle = "Classe A1" };
            var c2 = new Classe { Code = "B1", Libelle = "Classe B1" };

            ctx.Classes.AddRange(c1, c2);

            ctx.SaveChanges();
        }
    }
}
