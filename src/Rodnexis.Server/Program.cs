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

app.Run();
