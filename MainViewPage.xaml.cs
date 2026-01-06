using System;
using System.Linq;
using Microsoft.Maui.Controls;
using System.IO;
using Microsoft.Maui.Storage;
using Abdoul_MauiAppUA3.Data;
using Abdoul_MauiAppUA3.Model;

namespace Abdoul_MauiAppUA3
{
    public partial class MainViewPage : ContentPage
    {
        private Produit _produitSelectionnePourModif;

        public MainViewPage()
        {
            InitializeComponent();
            System.Diagnostics.Debug.WriteLine("Chemin BD => " + Path.Combine(FileSystem.AppDataDirectory, "StockManager.db"));
            AfficherTous();
        }

        //   Helpers d'affichage
        private void MasquerToutesSections()
        {
            ListeSection.IsVisible = false;
            AjouterSection.IsVisible = false;
            ModifierSection.IsVisible = false;
            SupprimerSection.IsVisible = false;
            RechercherSection.IsVisible = false;
        }

     
        //   TOUS LES PRODUITS
        private void AfficherTous()
        {
            SectionTitleLabel.Text = "Tous les produits";
            SectionInfoLabel.Text = "Liste des produits enregistrés dans la base.";

            MasquerToutesSections();
            ListeSection.IsVisible = true;

            ProduitsMessageLabel.IsVisible = false;

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    var produits = db.Produits.ToList();
                    ProduitsCollection.ItemsSource = produits;

                    if (!produits.Any())
                    {
                        ProduitsMessageLabel.IsVisible = true;
                        ProduitsMessageLabel.Text = "Aucun produit trouvé pour le moment.";
                    }
                }
            }
            catch (Exception ex)
            {
                ProduitsMessageLabel.IsVisible = true;
                ProduitsMessageLabel.Text = "Erreur chargement produits : " + ex.Message;
            }
        }

        private void Tous_Clicked(object sender, EventArgs e)
        {
            AfficherTous();
        }

        //   AJOUTER UN PRODUIT
        private void Ajouter_Clicked(object sender, EventArgs e)
        {
            SectionTitleLabel.Text = "Ajouter un produit";
            SectionInfoLabel.Text = "Remplis le formulaire pour ajouter un produit.";

            MasquerToutesSections();
            AjouterSection.IsVisible = true;

            AjouterMsgLabel.Text = "";
            AjouterMsgLabel.TextColor = Colors.Red;

            NomProduitEntry.Text = string.Empty;
            DescriptionProduitEditor.Text = string.Empty;
            PrixProduitEntry.Text = string.Empty;
        }

        private void EnregistrerProduit_Clicked(object sender, EventArgs e)
        {
            AjouterMsgLabel.Text = "";
            AjouterMsgLabel.TextColor = Colors.Red;

            string nom = (NomProduitEntry.Text ?? string.Empty).Trim();
            string desc = (DescriptionProduitEditor.Text ?? string.Empty).Trim();
            string prixTexte = (PrixProduitEntry.Text ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(nom))
            {
                AjouterMsgLabel.Text = "Le nom est requis.";
                return;
            }

            if (!double.TryParse(prixTexte, out double prix))
            {
                AjouterMsgLabel.Text = "Prix invalide.";
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    var produit = new Produit
                    {
                        Nom = nom,
                        Description = desc,
                        Prix = prix
                    };

                    db.Produits.Add(produit);
                    db.SaveChanges();
                }

                AjouterMsgLabel.TextColor = Colors.Green;
                AjouterMsgLabel.Text = "Produit ajouté avec succès !";

                NomProduitEntry.Text = string.Empty;
                DescriptionProduitEditor.Text = string.Empty;
                PrixProduitEntry.Text = string.Empty;
            }
            catch (Exception ex)
            {
                AjouterMsgLabel.Text = "Erreur : " + ex.Message;
                AjouterMsgLabel.TextColor = Colors.Red;
            }
        }
      //   MODIFIER UN PRODUIT
        private void Modifier_Clicked(object sender, EventArgs e)
        {
            SectionTitleLabel.Text = "Modifier un produit";
            SectionInfoLabel.Text = "Sélectionne un produit, modifie et enregistre.";

            MasquerToutesSections();
            ModifierSection.IsVisible = true;

            ModifierMsgLabel.Text = "";
            ChargerProduitsPourModification();
        }

        private void ChargerProduitsPourModification()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();
                    var produits = db.Produits.ToList();
                    ModifierProduitsCollection.ItemsSource = produits;
                }
            }
            catch (Exception ex)
            {
                ModifierMsgLabel.Text = "Erreur : " + ex.Message;
                ModifierMsgLabel.TextColor = Colors.Red;
            }

            ModifierNomEntry.Text = string.Empty;
            ModifierDescriptionEditor.Text = string.Empty;
            ModifierPrixEntry.Text = string.Empty;
            _produitSelectionnePourModif = null;
        }

        private void ModifierProduitsCollection_SelectionChanged(object sender, SelectionChangedEventArgs e)
{
    ModifierMsgLabel.Text = "";

    // AVANT : var selected = ModifierProduitsCollection.SelectedItem as Produit;
    var selected = e.CurrentSelection.FirstOrDefault() as Produit;

    _produitSelectionnePourModif = selected;

    if (selected != null)
    {
        ModifierNomEntry.Text = selected.Nom;
        ModifierDescriptionEditor.Text = selected.Description;
        ModifierPrixEntry.Text = selected.Prix.ToString();
    }
}


        private void EnregistrerModifProduit_Clicked(object sender, EventArgs e)
        {
            ModifierMsgLabel.Text = "";
            ModifierMsgLabel.TextColor = Colors.Red;

            if (_produitSelectionnePourModif == null)
            {
                ModifierMsgLabel.Text = "Sélectionne d'abord un produit.";
                return;
            }

            if (!double.TryParse((ModifierPrixEntry.Text ?? "").Trim(), out double prix))
            {
                ModifierMsgLabel.Text = "Prix invalide.";
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    var p = db.Produits.FirstOrDefault(x => x.Id == _produitSelectionnePourModif.Id);
                    if (p != null)
                    {
                        p.Nom = (ModifierNomEntry.Text ?? string.Empty).Trim();
                        p.Description = (ModifierDescriptionEditor.Text ?? string.Empty).Trim();
                        p.Prix = prix;
                        db.SaveChanges();
                    }
                }

                ModifierMsgLabel.TextColor = Colors.Green;
                ModifierMsgLabel.Text = "Produit modifié.";
                ChargerProduitsPourModification();
            }
            catch (Exception ex)
            {
                ModifierMsgLabel.Text = "Erreur : " + ex.Message;
                ModifierMsgLabel.TextColor = Colors.Red;
            }
        }

        //   SUPPRIMER UN PRODUIT
        private void Supprimer_Clicked(object sender, EventArgs e)
        {
            SectionTitleLabel.Text = "Supprimer un produit";
            SectionInfoLabel.Text = "Sélectionne un produit à supprimer.";

            MasquerToutesSections();
            SupprimerSection.IsVisible = true;

            SupprimerMsgLabel.Text = "";
            ChargerProduitsPourSuppression();
        }

        private void ChargerProduitsPourSuppression()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();
                    var produits = db.Produits.ToList();
                    SupprimerProduitsCollection.ItemsSource = produits;
                }
            }
            catch (Exception ex)
            {
                SupprimerMsgLabel.Text = "Erreur : " + ex.Message;
                SupprimerMsgLabel.TextColor = Colors.Red;
            }
        }

        private void SupprimerProduit_Clicked(object sender, EventArgs e)
        {
            SupprimerMsgLabel.Text = "";
            SupprimerMsgLabel.TextColor = Colors.Red;

            var produit = SupprimerProduitsCollection.SelectedItem as Produit;
            if (produit == null)
            {
                SupprimerMsgLabel.Text = "Sélectionne un produit.";
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    var p = db.Produits.FirstOrDefault(x => x.Id == produit.Id);
                    if (p != null)
                    {
                        db.Produits.Remove(p);
                        db.SaveChanges();
                    }
                }

                SupprimerMsgLabel.TextColor = Colors.Green;
                SupprimerMsgLabel.Text = "Produit supprimé.";
                ChargerProduitsPourSuppression();
            }
            catch (Exception ex)
            {
                SupprimerMsgLabel.Text = "Erreur : " + ex.Message;
                SupprimerMsgLabel.TextColor = Colors.Red;
            }
        }

        private void RefreshSupprimer_Clicked(object sender, EventArgs e)
        {
            SupprimerMsgLabel.Text = "";
            ChargerProduitsPourSuppression();
        }

        //   RECHERCHER UN PRODUIT
        private void Rechercher_Clicked(object sender, EventArgs e)
        {
            SectionTitleLabel.Text = "Rechercher un produit";
            SectionInfoLabel.Text = "Recherche par nom (contient).";

            MasquerToutesSections();
            RechercherSection.IsVisible = true;

            RechercheMsgLabel.Text = "";
            RechercheEntry.Text = string.Empty;
            RechercheProduitsCollection.ItemsSource = null;
        }

        private void LancerRecherche_Clicked(object sender, EventArgs e)
        {
            RechercheMsgLabel.Text = "";
            RechercheMsgLabel.TextColor = Colors.Red;

            var terme = (RechercheEntry.Text ?? string.Empty).Trim().ToLower();

            if (string.IsNullOrWhiteSpace(terme))
            {
                RechercheMsgLabel.Text = "Tape un nom ou une partie du nom.";
                RechercheProduitsCollection.ItemsSource = null;
                return;
            }

            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.EnsureCreated();

                    var resultats = db.Produits
                        .Where(p => (p.Nom ?? string.Empty).ToLower().Contains(terme))
                        .ToList();

                    RechercheProduitsCollection.ItemsSource = resultats;

                    if (resultats.Count == 0)
                    {
                        RechercheMsgLabel.Text = "Aucun produit trouvé.";
                        RechercheMsgLabel.TextColor = Colors.Red;
                    }
                    else
                    {
                        RechercheMsgLabel.Text = $"{resultats.Count} produit(s) trouvé(s).";
                        RechercheMsgLabel.TextColor = Colors.Green;
                    }
                }
            }
            catch (Exception ex)
            {
                RechercheMsgLabel.Text = "Erreur : " + ex.Message;
                RechercheMsgLabel.TextColor = Colors.Red;
            }
        }

        //   DECONNEXION
        private void Deconnexion_Clicked(object sender, EventArgs e)
        {
            Application.Current.MainPage = new MainPage();
        }
    }
}
