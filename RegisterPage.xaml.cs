using System;
using System.Linq;
using Microsoft.Maui.Controls;
using Abdoul_MauiAppUA3.Data;
using Abdoul_MauiAppUA3.Model;

namespace Abdoul_MauiAppUA3
{
    public partial class RegisterPage : ContentPage
    {
        public RegisterPage()
        {
            InitializeComponent();
        }

        private void CreerCompte_Clicked(object sender, EventArgs e)
        {
            MessageLabel.Text = "";
            MessageLabel.TextColor = Colors.Red;

            string nom = (NomUtilisateurEntry.Text ?? string.Empty).Trim();
            string mdp = (MotDePasseEntry.Text ?? string.Empty).Trim();
            string confirm = (ConfirmationEntry.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageLabel.Text = "Le nom d'utilisateur est requis.";
                return;
            }

            if (string.IsNullOrWhiteSpace(mdp))
            {
                MessageLabel.Text = "Le mot de passe est requis.";
                return;
            }

            if (mdp != confirm)
            {
                MessageLabel.Text = "Les mots de passe ne correspondent pas.";
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    // Vérifier si le nom existe déjà
                    var existe = db.Utilisateurs
                                   .Any(u => (u.NomUtilisateur ?? "").ToLower() == nom.ToLower());
                    if (existe)
                    {
                        MessageLabel.Text = "Ce nom d'utilisateur existe déjà.";
                        return;
                    }

                    var user = new Utilisateur
                    {
                        NomUtilisateur = nom,
                        NomComplet = nom,   // pour satisfaire la colonne NOT NULL
                        MotDePasse = mdp
                    };

                    db.Utilisateurs.Add(user);
                    db.SaveChanges();
                }

                MessageLabel.TextColor = Colors.Green;
                MessageLabel.Text = "Compte créé avec succès !";

                NomUtilisateurEntry.Text = string.Empty;
                MotDePasseEntry.Text = string.Empty;
                ConfirmationEntry.Text = string.Empty;
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message;
                MessageLabel.Text = "Erreur : " + ex.Message +
                                    (inner != null ? " / " + inner : "");
                MessageLabel.TextColor = Colors.Red;
            }
        }

        private void RetourConnexion_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new MainPage();
        }
    }
}
