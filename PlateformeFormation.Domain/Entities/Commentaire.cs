
// Commentaire.cs

namespace PlateformeFormation.Domain.Entities
{
    
    // Commentaire posté par un utilisateur.
    // Peut cibler une Formation (FormationId renseigné) | un Formateur
    // (FormateurId renseigné). Les deux peuvent être renseignés simultanément.
    // Au moins l'un des deux doit être non-null (contrainte SQL CK_Commentaire_Cible).
    // EstVisible permet à un admin de masquer un commentaire signalé sans le supprimer.
    
    public class Commentaire
    {
        //PK Clef primaire auto-incrémentée.
        public int Id { get; set; }

        //ID de l'auteur du commentaire. FK → Utilisateur.Id.
        public int AuteurId { get; set; }

        //ID de la formation ciblée. Nullable si cible = formateur uniquement.
        public int? FormationId { get; set; }

        //ID du formateur ciblé. Nullable si cible = formation uniquement.
        public int? FormateurId { get; set; }

        //Contenu textuel du commentaire (max 2000 caractères).
        public string Contenu { get; set; } = string.Empty;

        //Date de publication. Assignée par le serveur SQL (DEFAULT GETDATE()).
        public DateTime DateCommentaire { get; set; }

        
        // Visibilité du commentaire.
        // true = visible (défaut).
        // false = masqué par un admin suite à un signalement traité.
        
        public bool EstVisible { get; set; } = true;
    }
}
