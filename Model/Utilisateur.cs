namespace Abdoul_MauiAppUA3.Model
{
    public class Utilisateur
    {
        public int Id { get; set; }

        // Nom d'utilisateur pour la connexion
        public string NomUtilisateur { get; set; } = string.Empty;

        // Nom complet (la colonne NOT NULL qui existe déjà dans la BD)
        public string NomComplet { get; set; } = string.Empty;

        public string MotDePasse { get; set; } = string.Empty;
    }
}
