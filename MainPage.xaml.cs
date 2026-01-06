using System;
using System.Linq;
using Microsoft.Maui.Controls;
using Abdoul_MauiAppUA3.Data;

namespace Abdoul_MauiAppUA3
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        private void SeConnecterBtn_Clicked(object sender, EventArgs e)
        {
            MessageErreurLabel.Text = "";
            MessageErreurLabel.TextColor = Colors.Red;

            string nomSaisi = (NomUtilisateurEntry.Text ?? string.Empty).Trim();
            string mdpSaisi = (MotDePasseEntry.Text ?? string.Empty).Trim();

            if (string.IsNullOrEmpty(nomSaisi) || string.IsNullOrEmpty(mdpSaisi))
            {
                MessageErreurLabel.Text = "Entre ton nom d'utilisateur et ton mot de passe.";
                return;
            }

            bool connexionOK = false;

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    var user = db.Utilisateurs
                                 .FirstOrDefault(u =>
                                     (u.NomUtilisateur ?? "").Trim() == nomSaisi &&
                                     (u.MotDePasse ?? "").Trim() == mdpSaisi);

                    if (user != null)
                    {
                        connexionOK = true;
                    }
                }

                // fallback admin / 1234
                if (!connexionOK && nomSaisi == "admin" && mdpSaisi == "1234")
                {
                    connexionOK = true;
                }

                if (connexionOK)
                {
                    MessageErreurLabel.TextColor = Colors.Green;
                    MessageErreurLabel.Text = "Connexion réussie";
                    Application.Current.MainPage = new MainViewPage();
                }
                else
                {
                    MessageErreurLabel.Text = "Identifiants incorrects";
                }
            }
            catch (Exception ex)
            {
                var inner = ex.InnerException?.Message;
                MessageErreurLabel.Text = "Erreur base : " + ex.Message +
                                          (inner != null ? " / " + inner : "");
                MessageErreurLabel.TextColor = Colors.Red;
            }
        }

        private void CreerCompte_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new RegisterPage();
        }

        private void MotPasseOublie_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new ForgotPasswordPage();
        }
        private void Deconnexion_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new MainPage();
        }


    }
}
