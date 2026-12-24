namespace Rodnexis.Shared.Models;

/// <summary>
/// Un appareil enregistré dans RODNEXIS : un PC, un téléphone...
/// Ce modèle est partagé par l'application Windows, le mobile
/// et le serveur, pour que tout le monde parle de la même chose.
/// </summary>
public class Appareil
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Nom { get; set; } = string.Empty;
    public string Systeme { get; set; } = string.Empty;
    public bool EnLigne { get; set; }
    public DateTime DerniereConnexion { get; set; }

    public string Etat => EnLigne ? "En ligne" : "Hors ligne";
}