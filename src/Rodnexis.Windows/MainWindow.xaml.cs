using System.Collections.ObjectModel;
using System.IO;
using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Rodnexis.Shared.Models;
using System.Windows.Media;

namespace Rodnexis.Windows;

public partial class MainWindow : Window
{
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

    // Aucune session pour l'instant : l'historique viendra du serveur (Phase 3).
    private readonly ObservableCollection<Session> _sessions = new();

    private Parametres _parametres = new();

    private static readonly string CheminParametres = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
        "RODNEXIS",
        "parametres.json");
        // Appareils ajoutés par l'utilisateur, sauvegardés en local.
// Plus tard, ils viendront du serveur (Phase 3).
private readonly List<Appareil> _appareilsAjoutes = new();

private static readonly string CheminAppareils = Path.Combine(
    Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
    "RODNEXIS",
    "appareils.json");

    public MainWindow()
    {
        InitializeComponent();
        ChargerParametres();
        AppliquerParametres();
        ChargerAppareilsAjoutes();
        ListeAppareils.ItemsSource = _appareils;
        ListeSessions.ItemsSource = _sessions;
        NavTableauDeBord_Click(this, new RoutedEventArgs());
_       = ChargerAppareilsServeurAsync();
         }
private void ActiverNavigation(Button boutonActif)
{
    Button[] boutons =
    {
        NavTableauDeBordButton,
        NavAppareilsButton,
        NavSessionsButton,
        NavParametresButton
    };

    foreach (Button bouton in boutons)
    {
        bool estActif = bouton == boutonActif;

        bouton.Background = estActif
            ? (Brush)FindResource("DegradePrincipal")
            : Brushes.Transparent;

        bouton.Foreground = estActif
            ? Brushes.White
            : (Brush)FindResource("TexteSecondaire");
    }
}
private void NavTableauDeBord_Click(object sender, RoutedEventArgs e)
{
   ActiverNavigation(NavTableauDeBordButton);
NombreAppareilsTexte.Text = _appareils.Count.ToString();
NombreEnLigneTexte.Text = _appareils.Count(a => a.EnLigne).ToString();
NombreSessionsTexte.Text = _sessions.Count.ToString();
ZoneTableauDeBord.Visibility = Visibility.Visible;
TitrePage.Text = "Tableau de bord";
        TextePage.Text = $"{_appareils.Count} appareils enregistrés, {_appareils.Count(a => a.EnLigne)} en ligne.";
        BoutonAction.Content = "Ajouter un appareil";
        BoutonAction.Visibility = Visibility.Visible;
        ListeAppareils.Visibility = Visibility.Collapsed;
        ListeSessions.Visibility = Visibility.Collapsed;
        ZoneParametres.Visibility = Visibility.Collapsed;
    }

   private void NavAppareils_Click(object sender, RoutedEventArgs e)
{
   ActiverNavigation(NavAppareilsButton);
ZoneTableauDeBord.Visibility = Visibility.Collapsed;
TitrePage.Text = "Mes appareils";
        TextePage.Text = "Tes appareils enregistrés et leur état.";
        BoutonAction.Content = "Ajouter un appareil";
        BoutonAction.Visibility = Visibility.Visible;
        ListeAppareils.Visibility = Visibility.Visible;
        ListeSessions.Visibility = Visibility.Collapsed;
        ZoneParametres.Visibility = Visibility.Collapsed;
    }

   private void NavSessions_Click(object sender, RoutedEventArgs e)
{
    ActiverNavigation(NavSessionsButton);
    ZoneTableauDeBord.Visibility = Visibility.Collapsed;
    TitrePage.Text = "Sessions";
        TextePage.Text = _sessions.Count == 0
            ? "Aucune session pour le moment. L'historique apparaîtra ici quand tu contrôleras un appareil. Chaque session est visible et peut être arrêtée immédiatement."
            : $"{_sessions.Count} session(s) enregistrée(s). Chaque session est visible et peut être arrêtée immédiatement.";
        BoutonAction.Visibility = Visibility.Collapsed;
        ListeAppareils.Visibility = Visibility.Collapsed;
        ListeSessions.Visibility = Visibility.Visible;
        ZoneParametres.Visibility = Visibility.Collapsed;
    }

    private void NavParametres_Click(object sender, RoutedEventArgs e)
{
    ActiverNavigation(NavParametresButton);
    ZoneTableauDeBord.Visibility = Visibility.Collapsed;
    TitrePage.Text = "Paramètres";
        TextePage.Text = "Préférences locales de cette application. L'autorisation explicite avant chaque contrôle reste toujours obligatoire.";
        BoutonAction.Visibility = Visibility.Collapsed;
        ListeAppareils.Visibility = Visibility.Collapsed;
        ListeSessions.Visibility = Visibility.Collapsed;
        ZoneParametres.Visibility = Visibility.Visible;
    }

    private void ChargerParametres()
    {
        try
        {
            if (!File.Exists(CheminParametres))
            {
                return;
            }

            string json = File.ReadAllText(CheminParametres);
            _parametres = JsonSerializer.Deserialize<Parametres>(json) ?? new Parametres();
        }
        catch
        {
            _parametres = new Parametres();
        }
    }

    private void AppliquerParametres()
    {
        NomAppareilParametreTextBox.Text = _parametres.NomAppareil;
        NotificationsCheckBox.IsChecked = _parametres.Notifications;

        foreach (ComboBoxItem item in QualiteEcranComboBox.Items)
        {
            if (item.Content?.ToString() == _parametres.QualiteEcran)
            {
                QualiteEcranComboBox.SelectedItem = item;
                break;
            }
        }

        if (_appareils.Count > 0)
        {
            _appareils[0].Nom = _parametres.NomAppareil;
        }
    }

    private void EnregistrerParametres_Click(object sender, RoutedEventArgs e)
    {
        string nom = NomAppareilParametreTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(nom))
        {
            MessageParametres.Text = "Le nom de l'appareil ne peut pas être vide.";
            return;
        }

        _parametres.NomAppareil = nom;
        _parametres.Notifications = NotificationsCheckBox.IsChecked == true;
        _parametres.QualiteEcran =
            (QualiteEcranComboBox.SelectedItem as ComboBoxItem)?.Content?.ToString()
            ?? "Équilibrée";

        string dossier = Path.GetDirectoryName(CheminParametres)!;
        Directory.CreateDirectory(dossier);

        string json = JsonSerializer.Serialize(
            _parametres,
            new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(CheminParametres, json);

        AppliquerParametres();
        MessageParametres.Text = "Paramètres enregistrés.";
    }
private void ChargerAppareilsAjoutes()
{
    try
    {
        if (!File.Exists(CheminAppareils))
        {
            return;
        }

        string json = File.ReadAllText(CheminAppareils);
        List<Appareil> appareils =
            JsonSerializer.Deserialize<List<Appareil>>(json) ?? new List<Appareil>();

        foreach (Appareil appareil in appareils)
        {
            _appareilsAjoutes.Add(appareil);
            _appareils.Add(appareil);
        }
    }
    catch
    {
        // Fichier illisible : on repart sans appareils ajoutés.
    }
}
private async Task ChargerAppareilsServeurAsync()
{
    try
    {
        using HttpClient client = new();
        List<Appareil>? appareilsServeur =
            await client.GetFromJsonAsync<List<Appareil>>(
                "http://localhost:5080/appareils");

        if (appareilsServeur is null)
        {
            return;
        }

        // Le serveur a répondu : ses appareils remplacent les exemples locaux.
        foreach (Appareil exemple in _appareils
                     .Where(a => a.Nom.Contains("(exemple)"))
                     .ToList())
        {
            _appareils.Remove(exemple);
        }

        foreach (Appareil appareil in appareilsServeur)
        {
            if (!_appareils.Any(a => a.Nom == appareil.Nom))
            {
                _appareils.Add(appareil);
            }
        }

        // Rafraîchir les compteurs si on est encore sur le tableau de bord.
        if (ZoneTableauDeBord.Visibility == Visibility.Visible)
        {
            NavTableauDeBord_Click(this, new RoutedEventArgs());
        }
    }
    catch
    {
        // Serveur éteint ou injoignable : on garde la liste locale.
    }
}
private async Task EnvoyerAppareilServeurAsync(Appareil appareil)
{
    try
    {
        using HttpClient client = new();
        await client.PostAsJsonAsync(
            "http://localhost:5080/appareils",
            appareil);
    }
    catch
    {
        // Serveur éteint : l'appareil reste sauvegardé en local.
    }
}

private void SauvegarderAppareilsAjoutes()
{
    string dossier = Path.GetDirectoryName(CheminAppareils)!;
    Directory.CreateDirectory(dossier);

    string json = JsonSerializer.Serialize(
        _appareilsAjoutes,
        new JsonSerializerOptions { WriteIndented = true });
    File.WriteAllText(CheminAppareils, json);
}
private void SupprimerAppareil_Click(object sender, RoutedEventArgs e)
{
    if (sender is not Button bouton || bouton.Tag is not Appareil appareil)
    {
        return;
    }

    if (!_appareilsAjoutes.Contains(appareil))
    {
        MessageBox.Show(
            "Cet appareil ne peut pas être supprimé ici.",
            "RODNEXIS Remote",
            MessageBoxButton.OK,
            MessageBoxImage.Information);
        return;
    }

    MessageBoxResult resultat = MessageBox.Show(
        $"Supprimer « {appareil.Nom} » de tes appareils ?",
        "RODNEXIS Remote",
        MessageBoxButton.YesNo,
        MessageBoxImage.Question);

    if (resultat != MessageBoxResult.Yes)
    {
        return;
    }

    _appareilsAjoutes.Remove(appareil);
    _appareils.Remove(appareil);
    SauvegarderAppareilsAjoutes();
}

    private async void BoutonAction_Click(object sender, RoutedEventArgs e)
    {
        var fenetre = new AjouterAppareilWindow
        {
            Owner = this
        };

        if (fenetre.ShowDialog() != true)
        {
            return;
        }

        Appareil nouvelAppareil = new Appareil
{
    Nom = fenetre.NomAppareil,
    Systeme = "À configurer",
    EnLigne = false,
    DerniereConnexion = DateTime.Now
};

_appareilsAjoutes.Add(nouvelAppareil);
_appareils.Add(nouvelAppareil);
SauvegarderAppareilsAjoutes();
await EnvoyerAppareilServeurAsync(nouvelAppareil);

        NavAppareils_Click(this, new RoutedEventArgs());
    }
}