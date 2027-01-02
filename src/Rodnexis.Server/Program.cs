using Microsoft.EntityFrameworkCore;
using Rodnexis.Server.Data;
using Rodnexis.Shared.Models;


var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<RodnexisDbContext>(options =>
    options.UseSqlite("Data Source=rodnexis.db"));

var app = builder.Build();
// Crée la base si elle n'existe pas encore, et les appareils
// d'exemple si la table est vide.
using (var scope = app.Services.CreateScope())
{
    var db = scope.ServiceProvider.GetRequiredService<RodnexisDbContext>();
    db.Database.EnsureCreated();

    if (!db.Appareils.Any())
    {
        db.Appareils.AddRange(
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
            });
        db.SaveChanges();
    }
}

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

app.MapGet("/appareils", async (RodnexisDbContext db) =>
    await db.Appareils.ToListAsync());

app.MapPost("/appareils", async (Appareil nouvelAppareil, RodnexisDbContext db) =>
{
    if (string.IsNullOrWhiteSpace(nouvelAppareil.Nom))
    {
        return Results.BadRequest("Le nom de l'appareil est obligatoire.");
    }

    nouvelAppareil.Nom = nouvelAppareil.Nom.Trim();

    if (await db.Appareils.AnyAsync(a => a.Nom == nouvelAppareil.Nom))
    {
        return Results.Conflict("Un appareil avec ce nom existe déjà.");
    }

    nouvelAppareil.EnLigne = false;
    nouvelAppareil.DerniereConnexion = DateTime.UtcNow;
    db.Appareils.Add(nouvelAppareil);
    await db.SaveChangesAsync();

    return Results.Created($"/appareils/{nouvelAppareil.Nom}", nouvelAppareil);
});

app.Run();
