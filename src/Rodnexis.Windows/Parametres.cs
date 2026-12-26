namespace Rodnexis.Windows;

/// <summary>
/// Préférences locales de l'application Windows.
/// Elles sont sauvegardées dans un fichier JSON
/// dans le dossier utilisateur.
/// </summary>
public class Parametres
{
    public string NomAppareil { get; set; } = Environment.MachineName;
    public bool Notifications { get; set; } = true;
    public string QualiteEcran { get; set; } = "Équilibrée";
}
