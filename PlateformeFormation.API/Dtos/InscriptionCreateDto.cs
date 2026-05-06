
// API/Dtos/InscriptionCreateDto.cs

namespace PlateformeFormation.API.Dtos
{
    //DTO reçu par POST /api/Inscription.
    public class InscriptionCreateDto
    {
        //ID de la formation à rejoindre.
        public int FormationId { get; set; }
    }
}