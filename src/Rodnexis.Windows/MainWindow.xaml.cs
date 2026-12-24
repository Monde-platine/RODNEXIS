using System.Windows;

namespace Rodnexis.Windows;

public partial class MainWindow : Window
{
    public MainWindow()
    {
        InitializeComponent();
    }

    private void NavTableauDeBord_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Tableau de bord";
        TextePage.Text = "Aucun appareil pour le moment. Ajoute ton premier appareil pour commencer.";
        BoutonAction.Content = "Ajouter un appareil";
        BoutonAction.Visibility = Visibility.Visible;
    }

    private void NavAppareils_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Mes appareils";
        TextePage.Text = "La liste de tes appareils apparaîtra ici, avec leur état : en ligne ou hors ligne.";
        BoutonAction.Content = "Ajouter un appareil";
        BoutonAction.Visibility = Visibility.Visible;
    }

    private void NavSessions_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Sessions";
        TextePage.Text = "Historique des sessions de contrôle. Chaque session est visible et peut être arrêtée immédiatement.";
        BoutonAction.Visibility = Visibility.Collapsed;
    }

    private void NavParametres_Click(object sender, RoutedEventArgs e)
    {
        TitrePage.Text = "Paramètres";
        TextePage.Text = "Compte, sécurité, autorisations et préférences de l'application.";
        BoutonAction.Visibility = Visibility.Collapsed;
    }
}