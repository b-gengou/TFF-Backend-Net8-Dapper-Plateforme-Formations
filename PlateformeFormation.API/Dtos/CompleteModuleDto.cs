
// API/Dtos/CompleteModuleDto.cs

namespace PlateformeFormation.API.Dtos
{
    //DTO reçu par POST /api/ModuleProgression/terminer.
    public class CompleteModuleDto
    {
        //ID du module à marquer comme terminé.
        public int ModuleId { get; set; }
    }
}