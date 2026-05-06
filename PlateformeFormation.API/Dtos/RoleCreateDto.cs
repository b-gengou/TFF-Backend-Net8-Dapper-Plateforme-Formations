
namespace PlateformeFormation.API.Dtos
{
    // DTO utilisé pour créer un nouveau rôle.
    //DTO reçu par POST /api/Role.
    public class RoleCreateDto
    {
        //Nom du rôle (exemple : "Admin", "Formateur", "Apprenant").
        public string Nom { get; set; } = string.Empty;
    }
}