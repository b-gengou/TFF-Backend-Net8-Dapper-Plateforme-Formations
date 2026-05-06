
// Les trois entités Question.cs, Reponse.cs et TentativeQcm.cs
// sont liées au système de QCM pour les modules de formation.
// "Création des QCM et exercices" / "validation de compétences (QCM)"


using System;

namespace PlateformeFormation.Domain.Entities
{
    // Représente une tentative de QCM effectuée par un apprenant sur un module.
    // Permet de tracer l'historique des tentatives et les scores obtenus.
    // Un apprenant peut faire plusieurs tentatives sur le même QCM.
    
    public class TentativeQcm
    {
        //Identifiant unique de la tentative.
        public int Id { get; set; }

        //Identifiant de l'utilisateur ayant passé le QCM.
        public int UtilisateurId { get; set; }

        //Identifiant du module dont le QCM a été passé.
        public int ModuleId { get; set; }

        //Nombre de bonnes réponses obtenues.
        public int Score { get; set; }

        //Nombre total de questions du QCM au moment de la tentative.
        public int Total { get; set; }

        
        // Indique si la tentative est réussie (score >= seuil de réussite).
        // Seuil par défaut : 60% (configurable, voir dans dans QcmController).
        
        public bool Reussi { get; set; }

        //Date et heure de la tentative (assignée côté serveur).
        public DateTime DateTentative { get; set; }
    }
}