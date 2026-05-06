
// Les trois entités Question.cs, Reponse.cs et TentativeQcm.cs
// sont liées au système de QCM pour les modules de formation.
// "Création des QCM et exercices" / "validation de compétences (QCM)"


namespace PlateformeFormation.Domain.Entities
{
    
    // Représente une réponse possible à une question de QCM.
    // Chaque question a plusieurs réponses dont une seule est correcte.
    // !!! : EstCorrecte n'est jamais envoyé au frontend
    // (il est exclu des DTOs de lecture — ReponseReadDto).
    // Seul QcmController l'utilise côté serveur pour la correction.
    
    public class Reponse
    {
        //Identifiant unique de la réponse.
        public int Id { get; set; }


        // Identifiant de la question parente.
        // FK vers Question. on delete cascade : question supprimée = ses réponses aussi.
        
        public int QuestionId { get; set; }

        //Texte de la réponse affiché à l'apprenant.
        public string Texte { get; set; } = string.Empty;

        
        // Indique si cette réponse est la bonne réponse.
        // !!! ne pas exposer dans les DTOs de lecture (ReponseReadDto).
        // Utilisé uniquement par QcmController.ValiderQcm() côté serveur.
        
        public bool EstCorrecte { get; set; }
    }
}