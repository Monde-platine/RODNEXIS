var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

app.MapGet("/", () => "RODNEXIS Server OK");

app.MapGet("/sante", () => new
{
    statut = "ok",
    service = "RODNEXIS Remote",
    heure = DateTime.UtcNow
});

app.Run();
