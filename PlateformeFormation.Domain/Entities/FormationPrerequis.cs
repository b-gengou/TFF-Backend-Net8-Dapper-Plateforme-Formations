
// FormationPrerequis.cs

namespace PlateformeFormation.Domain.Entities
{
    // Représente un lien de prérequis entre deux formations.
    // ce qui veut dire : pour s'inscrire à FormationId, l'utilisateur
    // doit avoir terminé  (statut = "Terminé") la FormationRequiseId.
    // Relation N <--> N entre formations.
    // PK composite (FormationId, FormationRequiseId) en SQL.
    // Contrainte CHECK empêche qu'une formation soit son propre prérequis
    // et (soit il y a un prérequis soit pas : dans le second cas de figure, c'est renseigné).
    
    public class FormationPrerequis
    {
        
        // Identifiant de la formation cible (celle qui exige le prérequis).
        // FK vers Formation. on delete cascadde
        
        public int FormationId { get; set; }

        
        // Identifiant de la formation qui doit être terminée en prérequis.
        // FK vers Formation.
        
        public int FormationRequiseId { get; set; }
    }
}