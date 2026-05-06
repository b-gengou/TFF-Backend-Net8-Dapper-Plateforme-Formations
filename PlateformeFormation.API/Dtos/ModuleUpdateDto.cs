// DTO reçu par PUT /api/Formation/module/{id}.


using System.ComponentModel.DataAnnotations;

namespace PlateformeFormation.API.Dtos
{
    //DTO reçu lors de la mise à jour d'un module.
    public class ModuleUpdateDto
    {
        //Titre obligatoire du module.
        [Required(ErrorMessage = "Le titre du module est obligatoire.")]
        public string Titre { get; set; } = string.Empty;

        //Description du contenu du module. Optionnel.
        public string? Description { get; set; }

        //Ordre d'affichage du module dans la formation.
        public int Ordre { get; set; }

        //Durée estimée du module en minutes. Optionnel.
        public int? DureeMinutes { get; set; }

        // URL de la vidéo du module. Optionnel.
        // Exemples : https://youtube.com/watch?v=XXX  |  https://vimeo.com/XXX
        
        public string? VideoUrl { get; set; }

        
        // Chemin vers le PDF du support de cours. Optionnel.
        // --> /uploads/pdf/monmochefichier.pdf
        
        public string? PdfUrl { get; set; }


        // Type de la vidéo. Optionnel ( null si pas de vidéo et sinon 'youtube', 'vimeo', 'local').
 
        public string? VideoType { get; set; }

        // Lien vers un site web externe (ressource, article, documentation...). Optionnel.
        //  https://developer.mozilla.org/fr/docs/Web/HTML
       
        public string? LienWeb { get; set; }
    }
}