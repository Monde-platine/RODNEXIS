using Microsoft.EntityFrameworkCore;
using Rodnexis.Shared.Models;

namespace Rodnexis.Server.Data;

// La porte d'entrée vers la base de données du serveur.
// Chaque DbSet correspond à une table.
public class RodnexisDbContext : DbContext
{
    public RodnexisDbContext(DbContextOptions<RodnexisDbContext> options)
        : base(options)
    {
    }

    public DbSet<Appareil> Appareils => Set<Appareil>();
}