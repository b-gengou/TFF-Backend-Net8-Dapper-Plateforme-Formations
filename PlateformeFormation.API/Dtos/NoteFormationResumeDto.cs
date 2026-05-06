
// DTO est retourné par GET /api/NoteFormation/{formationId}.


namespace PlateformeFormation.API.Dtos
{
    // Résumé des notes pour une formation.
    // Retourné par GET /api/NoteFormation/{formationId}.
    // Affiché sur les pages de liste et de détail des formations.
    // Exigence : "Noter (4.5/5) une formation"
    //
    public class NoteFormationResumeDto
    {
        //ID de la formation.
        public int FormationId { get; set; }

        
        // Moyenne des notes (arrondie à 1 décimale, ex : 4.3).
        // Null si aucune note n'a encore été soumise.
        
        public decimal? Moyenne { get; set; }

        //Nombre total de notes soumises pour cette formation.
        public int NombreNotes { get; set; }
    }
}
