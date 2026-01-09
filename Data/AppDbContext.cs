using Domain;
using Microsoft.EntityFrameworkCore;

namespace Data
{
    public class AppDbContext : DbContext
    {
        public DbSet<Etudiant> Etudiants => Set<Etudiant>();
        public DbSet<Inscription> Inscriptions => Set<Inscription>();
        public DbSet<AnneeScolaire> AnneesScolaires => Set<AnneeScolaire>();
        public DbSet<Classe> Classes => Set<Classe>();

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Etudiant>(b =>
            {
                b.HasKey(e => e.Id);
                b.Property(e => e.Matricule).IsRequired();
                b.Property(e => e.Nom).IsRequired();
                b.Property(e => e.Prenom).IsRequired();
            });

            modelBuilder.Entity<AnneeScolaire>(b =>
            {
                b.HasKey(a => a.Id);
                b.Property(a => a.Code).IsRequired();
                b.Property(a => a.Libelle).IsRequired();
                b.Property(a => a.Statut).HasConversion<string>();
            });

            modelBuilder.Entity<Classe>(b =>
            {
                b.HasKey(c => c.Id);
                b.Property(c => c.Code).IsRequired();
                b.Property(c => c.Libelle).IsRequired();
            });

            modelBuilder.Entity<Inscription>(b =>
            {
                b.HasKey(i => i.Id);
                b.HasOne(i => i.Etudiant).WithMany(e => e.Inscriptions).HasForeignKey(i => i.EtudiantId);
                b.HasOne(i => i.AnneeScolaire).WithMany(a => a.Inscriptions).HasForeignKey(i => i.AnneeScolaireId);
                b.HasOne(i => i.Classe).WithMany(c => c.Inscriptions).HasForeignKey(i => i.ClasseId);
                b.Property(i => i.Montant).HasColumnType("decimal(10,2)");
            });
        }
    }
}
