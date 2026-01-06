using System;
using System.IO;
using System.Linq;
using Abdoul_MauiAppUA3.Model;

namespace Abdoul_MauiAppUA3.Data
{
    // Service pour gérer le chemin de la BD + seed de l'utilisateur admin
    public static class DatabaseService
    {
        public static string GetDatabasePath()
        {
            // Dossier local de l'appli
            string localPath = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);

            string basePath = Path.Combine(localPath, "AbdoulMauiAppUA3");
            Directory.CreateDirectory(basePath);

            // Nom du fichier SQLite
            return Path.Combine(basePath, "StockManager.db");
        }

        // Crée l'utilisateur admin une seule fois
        public static void SeedUser(AppDbContext db)
        {
            // Si aucun utilisateur n'existe, on crée admin / 1234
            if (!db.Utilisateurs.Any())
            {
                db.Utilisateurs.Add(new Utilisateur
                {
                    NomUtilisateur = "admin",
                    NomComplet = "Administrateur",
                    MotDePasse = "1234"
                });

                db.SaveChanges();
            }
        }
    }
}
