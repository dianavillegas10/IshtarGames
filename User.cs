using System;

namespace IshtarGames
{
    public class User
    {
        // Propiedades (características del usuario)
        public int UserID { get; set; }
        public string Username { get; set; }
        public string Password { get; set; }
        public bool IsBlocked { get; set; }
        public DateTime? BlockedUntil { get; set; }
        public int FailedAttempts { get; set; }
        public DateTime CreatedAt { get; set; }
        
        // Constructor vacío (necesario para MySQL)
        public User() { }

        // Constructor para crear usuarios nuevos
        public User(string username, string password)
        {
            Username = username;
            Password = password;
            IsBlocked = false;
            BlockedUntil = null;
            FailedAttempts = 0;
            CreatedAt = DateTime.Now;
        }
    }
}
