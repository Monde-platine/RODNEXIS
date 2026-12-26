using System.Windows;

namespace Rodnexis.Windows;

public partial class AjouterAppareilWindow : Window
{
    public string NomAppareil { get; private set; } = "";

    public AjouterAppareilWindow()
    {
        InitializeComponent();
        NomAppareilTextBox.Focus();
    }

    private void Valider_Click(object sender, RoutedEventArgs e)
    {
        string nom = NomAppareilTextBox.Text.Trim();

        if (string.IsNullOrWhiteSpace(nom))
        {
            MessageBox.Show("Entre un nom d'appareil.", "RODNEXIS Remote");
            return;
        }

        NomAppareil = nom;
        DialogResult = true;
    }

    private void Annuler_Click(object sender, RoutedEventArgs e)
    {
        DialogResult = false;
    }
}