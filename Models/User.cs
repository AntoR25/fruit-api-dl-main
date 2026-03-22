namespace fruit_api_dl_main.Models
{
    public class User
    {
        public int Id { get; set; }
        public string Username { get; set; } = "";
        public string Password { get; set; } = ""; // Pour prototype, mot de passe en clair
    }
}