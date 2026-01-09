using System;
using Microsoft.EntityFrameworkCore;
using Data;
using Services;
using Domain;

var builder = new DbContextOptionsBuilder<AppDbContext>();
var dbPath = "examen.db";
builder.UseSqlite($"Data Source={dbPath}");

using var ctx = new AppDbContext(builder.Options);
ctx.Database.EnsureCreated();
SeedData.EnsureSeeded(ctx);

var service = new InscriptionService(ctx);

while (true)
{
    Console.WriteLine();
    Console.WriteLine("--- MENU EXAMEN C# ---");
    Console.WriteLine("1. Faire une inscription");
    Console.WriteLine("2. Lister les inscriptions d'une classe");
    Console.WriteLine("0. Quitter");
    Console.Write("Votre choix: ");
    var key = Console.ReadLine();

    if (key == "0") break;

    if (key == "1")
    {
        // Ajouter une inscription
        var classes = service.GetClasses().ToList();
        Console.WriteLine("\n--- Sélectionner une classe ---");
        for (int i = 0; i < classes.Count; i++) 
            Console.WriteLine($"{i+1}. {classes[i].Code} - {classes[i].Libelle}");
        Console.Write("Numéro de la classe: ");
        if (!int.TryParse(Console.ReadLine(), out var ci) || ci < 1 || ci > classes.Count) 
        { 
            Console.WriteLine("❌ Choix invalide"); 
            continue; 
        }
        var classeId = classes[ci-1].Id;

        var etus = service.GetEtudiants().ToList();
        Console.WriteLine("\n--- Sélectionner un étudiant ---");
        for (int i = 0; i < etus.Count; i++) 
            Console.WriteLine($"{i+1}. {etus[i].Matricule} - {etus[i].Nom} {etus[i].Prenom}");
        Console.Write("Numéro de l'étudiant: ");
        if (!int.TryParse(Console.ReadLine(), out var ei) || ei < 1 || ei > etus.Count) 
        { 
            Console.WriteLine("❌ Choix invalide"); 
            continue; 
        }
        var etuId = etus[ei-1].Id;

        var annees = service.GetAnnees().ToList();
        Console.WriteLine("\n--- Sélectionner une année scolaire ---");
        for (int i = 0; i < annees.Count; i++) 
            Console.WriteLine($"{i+1}. {annees[i].Code} - {annees[i].Libelle} ({annees[i].Statut})");
        Console.Write("Numéro de l'année: ");
        if (!int.TryParse(Console.ReadLine(), out var ai) || ai < 1 || ai > annees.Count) 
        { 
            Console.WriteLine("❌ Choix invalide"); 
            continue; 
        }
        var anId = annees[ai-1].Id;

        Console.Write("Date (yyyy-MM-dd) ou Entrée pour aujourd'hui: ");
        var dateInput = Console.ReadLine();
        DateTime date = DateTime.Today;
        if (!string.IsNullOrWhiteSpace(dateInput) && !DateTime.TryParse(dateInput, out date)) 
        { 
            Console.WriteLine("❌ Date invalide"); 
            continue; 
        }

        Console.Write("Montant: ");
        if (!decimal.TryParse(Console.ReadLine(), out var montant)) 
        { 
            Console.WriteLine("❌ Montant invalide"); 
            continue; 
        }

        service.AddInscription(etuId, anId, classeId, date, montant);
        Console.WriteLine("✓ Inscription enregistrée avec succès.");
    }
    else if (key == "2")
    {
        var classes = service.GetClasses().ToList();
        Console.WriteLine("\n--- Lister les inscriptions ---");
        Console.WriteLine("Sélectionner une classe:");
        for (int i = 0; i < classes.Count; i++) 
            Console.WriteLine($"{i+1}. {classes[i].Code} - {classes[i].Libelle}");
        Console.Write("Numéro de la classe: ");
        if (!int.TryParse(Console.ReadLine(), out var ci) || ci < 1 || ci > classes.Count) 
        { 
            Console.WriteLine("❌ Choix invalide"); 
            continue; 
        }
        var classeId = classes[ci-1].Id;

        var inscriptions = service.GetInscriptionsByClasse(classeId).ToList();
        Console.WriteLine();
        Console.WriteLine($"📋 Inscriptions pour {classes[ci-1].Code} - {classes[ci-1].Libelle}");
        Console.WriteLine("═══════════════════════════════════════════════════════════════");
        if (!inscriptions.Any()) 
        { 
            Console.WriteLine("Aucune inscription trouvée."); 
            continue; 
        }
        foreach (var ins in inscriptions)
        {
            Console.WriteLine($"ID: {ins.Id}");
            Console.WriteLine($"  Date: {ins.Date:dd/MM/yyyy}");
            Console.WriteLine($"  Étudiant: {ins.Etudiant.Matricule} - {ins.Etudiant.Nom} {ins.Etudiant.Prenom}");
            Console.WriteLine($"  Année scolaire: {ins.AnneeScolaire.Code}");
            Console.WriteLine($"  Montant: {ins.Montant:C}");
            Console.WriteLine("───────────────────────────────────────────────────────────────");
        }
    }
    else
    {
        Console.WriteLine("❌ Choix inconnu. Veuillez réessayer.");
    }
}

Console.WriteLine("\n👋 Au revoir!");
