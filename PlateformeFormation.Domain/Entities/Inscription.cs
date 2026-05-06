
// Inscription.cs
using System;

namespace PlateformeFormation.Domain.Entities{
    
    // Représente l'inscription d'un utilisateur à une formation.
    // Une inscription est créée quand un apprenant rejoint une formation.
    // Elle passe automatiquement au statut "Terminé" quand tous
    // les modules de la formation ont été complétés
    // (l'attestation n'est générée qu'une fois tous les modules de la formations terminé ainsi que les QCM)
    
    public class Inscription
    {
        //Identifiant unique de l'inscription (PK SQL, IDENTITY).
        public int Id { get; set; }

        
        // Identifiant de l'utilisateur inscrit.
        // FK vers la table Utilisateur.
        
        public int UtilisateurId { get; set; }

        
        // Identifiant de la formation concernée.
        // FK vers la table Formation.
        // on delete cascade : si la formation est supprimée, ses inscriptions le sont aussi.
        
        public int FormationId { get; set; }

        
        // Date et heure de l'inscription.
        // Assignée côté serveur (DateTime.Now) : jamais envoyée par le client.
        
        public DateTime DateInscription { get; set; }

        
        // Statut actuel de l'inscription.
        // Valeurs possibles (contrainte CHECK en SQL) :
        // "EnCours"  : l'apprenant suit activement la formation (valeur par défaut)
        // "Terminé"  : tous les modules ont été complétés
        // auto update par ModuleProgressionController quand
        // HasCompletedAllModulesAsync() retourne true.        
        public string Statut { get; set; } = "EnCours";
    }
}