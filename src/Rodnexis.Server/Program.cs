using Rodnexis.Shared.Models;


var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "RODNEXIS Server OK");

app.MapGet("/sante", () => new
{
    statut = "ok",
    service = "RODNEXIS Remote",
    heure = DateTime.UtcNow
});
List<Appareil> appareils = new()
{
    new Appareil
    {
        Nom = "PC de Rodney (serveur)",
        Systeme = "Windows",
        EnLigne = true,
        DerniereConnexion = DateTime.UtcNow
    },
    new Appareil
    {
        Nom = "Téléphone de Rodney (serveur)",
        Systeme = "Android",
        EnLigne = false,
        DerniereConnexion = DateTime.UtcNow
    }
};

app.MapGet("/appareils", () => appareils);

app.MapPost("/appareils", (Appareil nouvelAppareil) =>
{
    if (string.IsNullOrWhiteSpace(nouvelAppareil.Nom))
    {
        return Results.BadRequest("Le nom de l'appareil est obligatoire.");
    }

    nouvelAppareil.Nom = nouvelAppareil.Nom.Trim();

    if (appareils.Any(a => a.Nom == nouvelAppareil.Nom))
    {
        return Results.Conflict("Un appareil avec ce nom existe déjà.");
    }

    nouvelAppareil.EnLigne = false;
    nouvelAppareil.DerniereConnexion = DateTime.UtcNow;
    appareils.Add(nouvelAppareil);

    return Results.Created($"/appareils/{nouvelAppareil.Nom}", nouvelAppareil);
});

app.Run();
