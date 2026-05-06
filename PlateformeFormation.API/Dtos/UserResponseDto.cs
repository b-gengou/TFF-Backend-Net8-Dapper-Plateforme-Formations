
// UserResponseDto.cs

namespace PlateformeFormation.API.Dtos
{
    
    // DTO renvoyé au client pour représenter un utilisateur.
    // Utilisé par GET /api/auth/me, GET /api/Utilisateurs, GET /api/Utilisateurs/{id}.
    // !!! ne contient jms le hash du mot de passe.
    //
    public class UserResponseDto
    {
        public int Id { get; set; }
        public string Nom { get; set; } = string.Empty;
        public string Prenom { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public int RoleId { get; set; }

        //Nom lisible du rôle — évite un GET /api/Role supplémentaire.
        public string RoleNom { get; set; } = string.Empty;

        //Courte biographie de l'utilisateur (page de profil).
        public string? Bio { get; set; }


        // Lien vers le portfolio externe.
        // Page de profil avec possibilité de lien vers portfolio
        // nullable car pas obligatoire,
        // et peut être laissé vide si l'utilisateur n'en a pas ou ne souhaite pas le partager.
        public string? LienPortfolio { get; set; }
    }
}