// API/Dtos/QcmAdminDtos.cs
//
// DTOs réservés aux Formateurs et Admins pour la page de gestion du QCM.
// Contrairement à QuestionReadDto et ReponseReadDto (utilisés par les apprenants),
// ces DTOs incluent EstCorrecte — la bonne réponse est visible pour la gestion.
//
// SÉCURITÉ :
//   Ces DTOs ne sont utilisés QUE par GET /api/Qcm/{moduleId}/questions/admin
//   qui est protégé par [Authorize(Roles = "Formateur,Admin")].
//   Les apprenants n'y ont jamais accès.

namespace PlateformeFormation.API.Dtos
{
    /// <summary>
    /// DTO renvoyé aux formateurs/admins pour une question avec ses réponses.
    /// Inclut EstCorrecte — réservé à la page de gestion du QCM.
    /// </summary>
    public class QuestionAvecReponsesAdminDto
    {
        /// <summary>Identifiant de la question.</summary>
        public int Id { get; set; }

        /// <summary>Ordre d'affichage dans le QCM.</summary>
        public int Ordre { get; set; }

        /// <summary>Texte de la question.</summary>
        public string Texte { get; set; } = string.Empty;

        /// <summary>
        /// Réponses avec EstCorrecte visible.
        /// Réservé aux formateurs et admins.
        /// </summary>
        public List<ReponseAdminDto> Reponses { get; set; } = new();
    }

    /// <summary>
    /// DTO réponse pour la gestion admin/formateur.
    /// Inclut EstCorrecte — ne jamais utiliser dans les pages apprenant.
    /// </summary>
    public class ReponseAdminDto
    {
        /// <summary>Identifiant de la réponse.</summary>
        public int Id { get; set; }

        /// <summary>Texte de la réponse.</summary>
        public string Texte { get; set; } = string.Empty;

        /// <summary>
        /// true = bonne réponse.
        /// Visible uniquement dans la page de gestion (formateur/admin).
        /// Jamais exposé aux apprenants.
        /// </summary>
        public bool EstCorrecte { get; set; }
    }
}
