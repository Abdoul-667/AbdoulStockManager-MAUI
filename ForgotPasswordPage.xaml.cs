using System;
using System.Linq;
using Microsoft.Maui.Controls;
using Abdoul_MauiAppUA3.Data;

namespace Abdoul_MauiAppUA3
{
    public partial class ForgotPasswordPage : ContentPage
    {
        public ForgotPasswordPage()
        {
            InitializeComponent();
        }

        private void ChangerMotDePasse_Clicked(object sender, EventArgs e)
        {
            MessageLabel.Text = "";
            MessageLabel.TextColor = Colors.Red;

            string nom = (NomUtilisateurEntry.Text ?? string.Empty).Trim();
            string nouveauMdp = (NouveauMotDePasseEntry.Text ?? string.Empty).Trim();
            string confirm = (ConfirmationEntry.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(nom))
            {
                MessageLabel.Text = "Le nom d'utilisateur est requis.";
                return;
            }

            if (string.IsNullOrWhiteSpace(nouveauMdp))
            {
                MessageLabel.Text = "Le nouveau mot de passe est requis.";
                return;
            }

            if (nouveauMdp != confirm)
            {
                MessageLabel.Text = "Les mots de passe ne correspondent pas.";
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    var user = db.Utilisateurs
                                 .FirstOrDefault(u => (u.NomUtilisateur ?? "").ToLower() == nom.ToLower());

                    if (user == null)
                    {
                        MessageLabel.Text = "Aucun utilisateur avec ce nom.";
                        return;
                    }

                    user.MotDePasse = nouveauMdp;
                    db.SaveChanges();
                }

                MessageLabel.TextColor = Colors.Green;
                MessageLabel.Text = "Mot de passe modifié avec succès !";

                NouveauMotDePasseEntry.Text = string.Empty;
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
