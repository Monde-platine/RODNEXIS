using System.Collections.ObjectModel;
using System.Windows;
using Rodnexis.Shared.Models;

namespace Rodnexis.Windows;

public partial class MainWindow : Window
{
    // Pour l'instant, des appareils d'exemple.
    // Plus tard, ils viendront du serveur (Phase 3).
    private readonly ObservableCollection<Appareil> _appareils = new()
    {
        new Appareil { Nom = "PC de Rodney", Systeme = "Windows 11", EnLigne = true },
        new Appareil { Nom = "Téléphone de Rodney", Systeme = "Android", EnLigne = true },
        new Appareil { Nom = "PC du salon", Systeme = "Windows 10", EnLigne = false },
    };

    public MainWindow()
    {
        InitializeComponent();
        ListeAppareils.ItemsSource = _appareils;
        ListeAppareils.DisplayMemberPath = "Nom";
    }

    private void NavTableauDeBord_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Tableau de bord";
        TextePage.Text = $"{_appareils.Count} appareils enregistrés, {_appareils.Count(a => a.EnLigne)} en ligne.";
        BoutonAction.Content = "Ajouter un appareil";
        BoutonAction.Visibility = Visibility.Visible;
        ListeAppareils.Visibility = Visibility.Collapsed;
    }

    private void NavAppareils_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Mes appareils";
        TextePage.Text = "Tes appareils enregistrés et leur état.";
        BoutonAction.Content = "Ajouter un appareil";
        BoutonAction.Visibility = Visibility.Visible;
        ListeAppareils.Visibility = Visibility.Visible;
    }

    private void NavSessions_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Sessions";
        TextePage.Text = "Historique des sessions de contrôle. Chaque session est visible et peut être arrêtée immédiatement.";
        BoutonAction.Visibility = Visibility.Collapsed;
        ListeAppareils.Visibility = Visibility.Collapsed;
    }

    private void NavParametres_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Paramètres";
        TextePage.Text = "Compte, sécurité, autorisations et préférences de l'application.";
        BoutonAction.Visibility = Visibility.Collapsed;
        ListeAppareils.Visibility = Visibility.Collapsed;
    }
}