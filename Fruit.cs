namespace FruitWebApp.Models; // Assure-toi d'avoir un namespace unique

public class Fruit
{
    public int Id { get; set; }
    public string? Name { get; set; }
    public bool Instock { get; set; } //favourites
    
    // AJOUTE CECI :
    public int UserId { get; set; } 
}