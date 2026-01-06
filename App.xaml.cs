using Abdoul_MauiAppUA3.Data;

namespace Abdoul_MauiAppUA3;

public partial class App : Application
{
    public App()
    {
        InitializeComponent();

        // Création / migration de la BD + seed de l'utilisateur admin
        using (var db = new AppDbContext())
        {
            db.Database.EnsureCreated();
            DatabaseService.SeedUser(db);
        }

        MainPage = new AppShell();
    }
}
