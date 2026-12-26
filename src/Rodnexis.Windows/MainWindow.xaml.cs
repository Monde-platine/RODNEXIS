using System.Collections.ObjectModel;
using System.Windows;
using Rodnexis.Shared.Models;

namespace Rodnexis.Windows;

public partial class MainWindow : Window
{
    // Pour l'instant, des appareils d'exemple.
    // Plus tard, ils viendront du serveur (Phase 3).
  // Le premier appareil est réel : c'est ce PC, lu depuis Windows.
// Les autres sont des exemples, en attendant le serveur (Phase 3).
private readonly ObservableCollection<Appareil> _appareils = new()
{
    new Appareil
    {
        Nom = Environment.MachineName,
        Systeme = Environment.OSVersion.VersionString,
        EnLigne = true,
        DerniereConnexion = DateTime.Now
    },
    new Appareil { Nom = "Téléphone de Rodney (exemple)", Systeme = "Android", EnLigne = true },
    new Appareil { Nom = "PC du salon (exemple)", Systeme = "Windows 10", EnLigne = false },
};

public MainWindow()
{
    InitializeComponent();
    ListeAppareils.ItemsSource = _appareils;
    ListeSessions.ItemsSource = _sessions;
    NavTableauDeBord_Click(this, new RoutedEventArgs());
}
// Aucune session pour l'instant : l'historique viendra du serveur (Phase 3).
private readonly ObservableCollection<Session> _sessions = new();

    private void NavTableauDeBord_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Tableau de bord";
        TextePage.Text = $"{_appareils.Count} appareils enregistrés, {_appareils.Count(a => a.EnLigne)} en ligne.";
        BoutonAction.Content = "Ajouter un appareil";
        BoutonAction.Visibility = Visibility.Visible;
        ListeAppareils.Visibility = Visibility.Collapsed;
        ListeSessions.Visibility = Visibility.Collapsed;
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
    TextePage.Text = _sessions.Count == 0
        ? "Aucune session pour le moment. L'historique apparaîtra ici quand tu contrôleras un appareil. Chaque session est visible et peut être arrêtée immédiatement."
        : $"{_sessions.Count} session(s) enregistrée(s). Chaque session est visible et peut être arrêtée immédiatement.";
    BoutonAction.Visibility = Visibility.Collapsed;
    ListeAppareils.Visibility = Visibility.Collapsed;
    ListeSessions.Visibility = Visibility.Visible;
}

    private void NavParametres_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Paramètres";
        TextePage.Text = "Compte, sécurité, autorisations et préférences de l'application.";
        BoutonAction.Visibility = Visibility.Collapsed;
        ListeAppareils.Visibility = Visibility.Collapsed;
    }
private void BoutonAction_Click(object sender, RoutedEventArgs e)
{
    var fenetre = new AjouterAppareilWindow
    {
        Owner = this
    };

    if (fenetre.ShowDialog() != true)
    {
        return;
    }

    _appareils.Add(new Appareil
    {
        Nom = fenetre.NomAppareil,
        Systeme = "À configurer",
        EnLigne = false,
        DerniereConnexion = DateTime.Now
    });

    NavAppareils_Click(this, new RoutedEventArgs());
}}