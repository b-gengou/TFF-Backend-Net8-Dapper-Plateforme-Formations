
// Entité représentant un module pédagogique appartenant à une formation.
// Module = unité de base d'une formation 


namespace PlateformeFormation.Domain.Entities
{
    //Représente un module (unité pédagogique) appartenant à une formation.
    //Les modules sont affichés dans l'ordre défini par la propriété Ordre.
  
    public class Module
    {
        //Identifiant unique du module (clé primaire SQL, IDENTITY).
        public int Id { get; set; }

        
        //Identifiant de la formation parente.
        //Clef étrangère vers la table Formation.
        //On delete cascade : formation est supprimée = ses modules sont aussi.
        
        public int FormationId { get; set; }

        //Titre du module affiché à l'utilisateur.
        public string Titre { get; set; } = string.Empty;

        //Description détaillée du contenu du module. Nullable — optionnel.
        public string? Description { get; set; }

        
        //Ordre d'affichage du module dans la formation.
        //Les modules sont triés par cette valeur dans les requêtes SQL (ORDER BY Ordre).
        
        public int Ordre { get; set; }

        //Durée estimée du module en minutes. Nullable — peut ne pas être renseignée.
        public int? DureeMinutes { get; set; }


        //URL de la vidéo du module. Nullable — optionnel.
        //Exemples :
        //  YouTube : https://www.youtube.com/watch?v=yhollooooo
        //  Vimeo   : https://vimeo.com/yhollooooo
        //  Local   : /uploads/videos/yhollooooo.mp4

        public string? VideoUrl { get; set; }

     
        //Chemin vers le fichier PDF du support de cours. Nullable — optionnel.
        //Exemple : /uploads/pdf/yhollooooo.pdf
        
        public string? PdfUrl { get; set; }


        //Type de la vidéo. Nullable — null si pas de vidéo
        //et sinon indique la plateforme d'hébergement :
        //valeurs possibles : 'youtube', 'vimeo', 'local'
        // Utilser côté React pour choisir le bon lecteur

        public string? VideoType { get; set; }

        //Lien vers un site web externe (ressource complémentaire, article, documentation...).
        //Nullable — optionnel.
        //Exemple : https://developer.mozilla.org/fr/docs/Web/HTML
        
        public string? LienWeb { get; set; }
    }
}