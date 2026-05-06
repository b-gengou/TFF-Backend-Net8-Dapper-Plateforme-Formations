
namespace PlateformeFormation.API.Dtos
{
    // DTO reçu par POST /api/auth/register.
    // Le rôle n'est PAS inclus — il est forcé à "Apprenant" (Id=3)
    // côté serveur pour empêcher l'auto-attribution de droits élevés.
        public class RegisterDto
    {
        //Nom de famille.
        public string Nom { get; set; } = string.Empty;

        //Prénom.
        public string Prenom { get; set; } = string.Empty;

        //Adresse email unique : sert d'identifiant de connexion.
        public string Email { get; set; } = string.Empty;

        //Mot de passe en clair (hashé via BCrypt côté serveur).
        public string MotDePasse { get; set; } = string.Empty;
    }
}