using Microsoft.EntityFrameworkCore;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// 1. Services
builder.Services.AddDbContext<FruitDb>(opt =>
    opt.UseInMemoryDatabase("FruitList"));

builder.Services.AddDatabaseDeveloperPageExceptionFilter();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo
    {
        Version = "v1",
        Title = "Fruit API",
        Description = "API pour gérer des listes de fruits uniques par utilisateur.",
    });
});

builder.Services.AddHttpClient();

var app = builder.Build();

// 2. Initialisation des données (Seed)
using (var scope = app.Services.CreateScope())
{
    var services = scope.ServiceProvider;
    var db = services.GetRequiredService<FruitDb>();
    var http = services.GetRequiredService<HttpClient>();

    db.Database.EnsureCreated();

    if (!db.Fruits.Any())
    {
        // On récupère les fruits de l'API externe
        var apiFruits = await http.GetFromJsonAsync<List<FruityFruit>>(
            "https://www.fruityvice.com/api/fruit/all");

        if (apiFruits != null)
        {
            // On distribue les 10 premiers fruits à CHAQUE utilisateur
            foreach (var f in apiFruits.Take(10))
            {
                // Copie pour Admin (UserId = 1)
                db.Fruits.Add(new Fruit { Name = f.Name, Instock = true, UserId = 1 });
                
                // Copie pour Toto (UserId = 2)
                db.Fruits.Add(new Fruit { Name = f.Name, Instock = true, UserId = 2 });
            }

            await db.SaveChangesAsync();
        }
    }
}

// 3. Routes (Endpoints)

app.MapGet("/", () => Results.Redirect("/fruits"));

// GET : Liste filtrée par UserId
app.MapGet("/fruits", async (int? userId, FruitDb db) =>
{
    if (userId.HasValue)
    {
        // Retourne uniquement les fruits appartenant à cet utilisateur
        var userFruits = await db.Fruits.Where(f => f.UserId == userId.Value).ToListAsync();
        return Results.Ok(userFruits);
    }
    return Results.Ok(await db.Fruits.ToListAsync());
})
.Produces<List<Fruit>>(200)
.WithTags("Fruits");

// GET BY ID
app.MapGet("/fruits/{id}", async (int id, FruitDb db) =>
    await db.Fruits.FindAsync(id) is Fruit fruit 
        ? Results.Ok(fruit) 
        : Results.NotFound())
.Produces<Fruit>(200)
.Produces(404);

// POST : Création (le front-end doit envoyer le UserId)
app.MapPost("/fruits", async (Fruit fruit, FruitDb db) =>
{
    db.Fruits.Add(fruit);
    await db.SaveChangesAsync();
    return Results.Created($"/fruits/{fruit.Id}", fruit);
})
.Produces<Fruit>(201);

// PUT : Mise à jour
app.MapPut("/fruits/{id}", async (int id, Fruit inputFruit, FruitDb db) =>
{
    var fruit = await db.Fruits.FindAsync(id);
    if (fruit is null) return Results.NotFound();

    fruit.Name = inputFruit.Name;
    fruit.Instock = inputFruit.Instock;
    // On ne change pas le UserId pour que le fruit reste au propriétaire

    await db.SaveChangesAsync();
    return Results.NoContent();
})
.Produces(204);

// DELETE : Suppression
app.MapDelete("/fruits/{id}", async (int id, FruitDb db) =>
{
    if (await db.Fruits.FindAsync(id) is Fruit fruit)
    {
        db.Fruits.Remove(fruit);
        await db.SaveChangesAsync();
        return Results.Ok(fruit);
    }
    return Results.NotFound();
})
.Produces<Fruit>(200);

// 4. Lancement
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.Run();

// 5. Modèles de données (On les garde ici pour la simplicité du fichier unique)

public class Fruit
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool Instock { get; set; }
    public int UserId { get; set; } // Identifie le propriétaire du fruit
}

public class FruityFruit
{
    public string? Name { get; set; }
}