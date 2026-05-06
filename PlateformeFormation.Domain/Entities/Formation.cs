
// Formation.cs
// Entité représentant une formation créée par un formateur.



using System;

namespace PlateformeFormation.Domain.Entities
{
    
    // Représente une formation créée par un formateur.
    // Contient toutes les métadonnées nécessaires pour l'affichage,
    // la gestion et le filtrage côté frontend.
    
    public class Formation
    {
        //Identifiant unique de la formation (PK SQL).
        public int Id { get; set; }

        
        // Titre de la formation : obligatoire.
        // Affiché dans les listes et les pages de détail.
        
        public string Titre { get; set; } = string.Empty;

        //Description longue du contenu et des objectifs de la formation.
        public string? Description { get; set; }

        
        // Date de création de la formation.
        // Assignée côté serveur (DateTime.Now) lors du POST : jamais envoyée par le client.        
        public DateTime DateCreation { get; set; }

        
        // Identifiant de l'utilisateur (Formateur ou Admin) qui a créé la formation.
        // Clé étrangère vers la table Utilisateur.
        
        public int CreateurId { get; set; }

        
        // Type de média principal utilisé dans la formation.
        // Valeurs attendues : Vidéo, PDF, QCM, Lab, Mixte.
        
        public string? MediaType { get; set; }

        
        // Mode de diffusion de la formation.
        // Valeurs attendues : Présentiel, Distanciel, Hybride.
        
        public string? ModeDiffusion { get; set; }

        
        // Langue de la formation : pour le moment juste FR.
        // Valeurs attendues : FR, EN, NL, DE, ES.
        // Utilisé pour le filtre de recherche côté frontend.
        
        public string? Langue { get; set; }

        
        // Niveau de difficulté de la formation.
        // Valeurs attendues : Débutant, Intermédiaire, Avancé.
        // Utilisé pour le filtre de recherche côté frontend.
        
        public string? Niveau { get; set; }        
        // Texte libre décrivant les prérequis nécessaires avant de suivre la formation.
        // Distinct des prérequis "structurés" gérés via la table FormationPrerequis.
        
        public string? Prerequis { get; set; }

        //URL d'une image de couverture affichée dans les cartes et pages de détail.
        // stockée dans la base SQL,
        // mais gérée côté frontend (upload + stockage dans /uploads/pictures/)
        // dans le cas où elle est renseignée et non disponible sur le web.
        public string? ImageUrl { get; set; }

         // Durée totale estimée de la formation en minutes.
        // Utilisé pour le filtre de recherche par durée côté frontend.
        
        public int? DureeMinutes { get; set; }


        // Visibilité de la formation.
        // false (défaut) = privée --> visible uniquement par le créateur et les admins.
        // true = publique --> visible par tous les visiteurs, même anonymes.        
        public bool EstPublique { get; set; } = false;
    }
}