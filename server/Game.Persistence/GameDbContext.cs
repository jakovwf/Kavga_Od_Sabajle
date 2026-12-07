using Microsoft.EntityFrameworkCore;

namespace Game.Persistence;

// Entiteti i migracije dolaze u fazi 2.
public class GameDbContext(DbContextOptions<GameDbContext> options) : DbContext(options);
