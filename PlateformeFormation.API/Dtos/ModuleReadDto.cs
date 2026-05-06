// DTO renvoyé au client pour représenter un module.
// Utilisé dans les endpoints GET (/api/Formation/{id}/modules).


namespace PlateformeFormation.API.Dtos
{
      //DTO renvoyé au client pour représenter un module.
    //Contient toutes les informations nécessaires à l'affichage
    //côté apprenant (vidéo, PDF, lien web).
    
    public class ModuleReadDto
    {
        //Identifiant unique du module.
        public int Id { get; set; }

        //Identifiant de la formation parente.
        public int FormationId { get; set; }

        //Titre du module.
        public string Titre { get; set; } = string.Empty;

        //Description du contenu du module. Null si non renseignée (optionnel)
        public string? Description { get; set; }

        //Ordre d'affichage du module dans la formation.
        public int Ordre { get; set; }

        //Durée estimée du module en minutes. Null si non renseignée (optionnel)
        public int? DureeMinutes { get; set; }


        //URL de la vidéo du module. Null si pas de vidéo (optionnel)
        // ex : https://youtube.com/watch?v=videolapluscool  --> pourrait, venir ici  /uploads/videos/fichier.mp4

        public string? VideoUrl { get; set; }


        //Chemin vers le PDF du support de cours. Optionnel (null si pas de PDF)
        //Exemple : /uploads/pdf/monfichierleplusinteressant.pdf

        public string? PdfUrl { get; set; }


        //Type de la vidéo. (null si pas de vidéo et sinon 'youtube', 'vimeo', 'local')
        
        public string? VideoType { get; set; }

   
        //Lien vers un site web externe. optitonnel et null si non renseigné.
        //Exemple : https://developer.mozilla.org/fr/docs/Web/HTML
        
        public string? LienWeb { get; set; }
    }
}