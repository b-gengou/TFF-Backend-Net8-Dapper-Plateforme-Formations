
namespace PlateformeFormation.API.Dtos
{
    //DTO reçu par POST /api/auth/changer-mot-de-passe.
    public class ChangePasswordDto
    {
        //Mot de passe actuel pour confirmation (vérifié via BCrypt).
        public string AncienMotDePasse { get; set; } = string.Empty;

        //Nouveau mot de passe en clair (sera hashé via BCrypt).
        public string NouveauMotDePasse { get; set; } = string.Empty;
    }
}