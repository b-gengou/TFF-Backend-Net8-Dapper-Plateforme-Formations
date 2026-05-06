
namespace PlateformeFormation.API.Dtos
{
    //DTO reçu par POST /api/auth/login.
    public class LoginDto
    {
        //Adresse email de l'utilisateur.
        public string Email { get; set; } = string.Empty;

        //Mot de passe en clair (sera vérifié via BCrypt).
        public string MotDePasse { get; set; } = string.Empty;
    }
}