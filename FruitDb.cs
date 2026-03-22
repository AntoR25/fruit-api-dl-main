using Microsoft.EntityFrameworkCore;

public class FruitDb : DbContext
{
    public FruitDb(DbContextOptions<FruitDb> options)
        : base(options) { }

    // Le nom ici doit être "Fruits" pour correspondre à ton Program.cs
    public DbSet<Fruit> Fruits => Set<Fruit>();
}