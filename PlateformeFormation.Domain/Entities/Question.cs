
// Les trois entités Question.cs, Reponse.cs et TentativeQcm.cs
// sont liées au système de QCM pour les modules de formation.
// "Création des QCM et exercices" / "validation de compétences (QCM)"


// Question.cs 
namespace PlateformeFormation.Domain.Entities
{
    
    // Représente une question appartenant au QCM d'un module.
    // Chaque module peut avoir plusieurs questions.
    
    public class Question
    {
        //Identifiant unique de la question.
        public int Id { get; set; }


        // Identifiant du module auquel appartient cette question.
        // FK vers Module. on delete cascade : module supprimé = ses questions aussi.

        public int ModuleId { get; set; }

        //Texte de la question affiché à l'apprenant.
        public string Texte { get; set; } = string.Empty;

        //Ordre d'affichage de la question dans le QCM.
        public int Ordre { get; set; }
    }
}