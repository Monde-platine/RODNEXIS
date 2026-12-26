using System.Collections.ObjectModel;
using System.IO;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using Rodnexis.Shared.Models;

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

    public MainWindow()
    {
        InitializeComponent();
        ChargerParametres();
        AppliquerParametres();
        ListeAppareils.ItemsSource = _appareils;
        ListeSessions.ItemsSource = _sessions;
        NavTableauDeBord_Click(this, new RoutedEventArgs());
    }

    private void NavTableauDeBord_Click(object sender, RoutedEventArgs e)
    {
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
    }
}