using Microsoft.EntityFrameworkCore;
using fruit_api_dl_main.Models;

namespace fruit_api_dl_main.Data
{
    public class ConnexionDB : DbContext
    {
        public ConnexionDB(DbContextOptions<ConnexionDB> options)
            : base(options)
        {
        }

        // Ajout du DbSet pour les utilisateurs
        public DbSet<User> Users => Set<User>();
    }
}