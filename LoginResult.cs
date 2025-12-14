namespace IshtarGames
{
    public class LoginResult
    {
        // Propiedades
        public bool Success { get; set; }      // ¿Login exitoso?
        public string Message { get; set; }    // Mensaje para el usuario
        public int UserID { get; set; }        // ID del usuario
        public string Username { get; set; }   // Nombre de usuario

        // Constructor
        public LoginResult()
        {
            Success = false;
            Message = "";
            UserID = 0;
            Username = "";
        }
    }
}