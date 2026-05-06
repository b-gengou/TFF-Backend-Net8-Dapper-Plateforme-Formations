using System.Collections.Generic;

namespace PlateformeFormation.API.Dtos
{
    
    // DTO renvoyé au frontend pour représenter une question avec ses réponses.
    // Utilisé par GET /api/Qcm/{moduleId}/questions.
    // !!! : ne contient PAS EstCorrecte dans les réponses.
    // La bonne réponse n'est jamais envoyée au frontend avant soumission.    
    public class QuestionReadDto
    {
        //Identifiant de la question.
        public int Id { get; set; }

        //Ordre d'affichage dans le QCM.
        public int Ordre { get; set; }

        //Texte de la question affiché à l'apprenant.
        public string Texte { get; set; } = string.Empty;

        
        // Liste des réponses possibles.
        // EstCorrecte est absent de ReponseReadDto :sécurité anti-triche.
        
        public List<ReponseReadDto> Reponses { get; set; } = new();
    }
}
