namespace Rodnexis.Shared.Models;

/// <summary>
/// Une session de contrôle RODNEXIS.
/// Une session est toujours visible par la personne devant l'écran
/// et peut être arrêtée immédiatement.
/// </summary>
public class Session
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public string Utilisateur { get; set; } = string.Empty;
    public string NomAppareil { get; set; } = string.Empty;
    public DateTime Debut { get; set; }
    public DateTime? Fin { get; set; }

    public TimeSpan Duree => (Fin ?? DateTime.Now) - Debut;

    public string Etat => Fin == null ? "En cours" : "Terminée";

    public string DebutTexte => Debut.ToString("dd/MM/yyyy HH:mm");

    public string DureeTexte => Duree.TotalHours >= 1
        ? $"{(int)Duree.TotalHours} h {Duree.Minutes:00} min"
        : $"{Duree.Minutes} min";
}

