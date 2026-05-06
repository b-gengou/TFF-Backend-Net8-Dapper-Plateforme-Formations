// API/Controllers/QcmController.cs
//
// MODIFICATION :
//   - Ajout de GET /api/Qcm/{moduleId}/questions/admin
//     → Réservé aux Formateurs et Admins
//     → Inclut EstCorrecte dans les réponses (pour la page de gestion)
//     → Les apprenants utilisent toujours GET /questions (sans EstCorrecte)

using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using PlateformeFormation.API.Dtos;
using PlateformeFormation.Domain.Entities;
using PlateformeFormation.Domain.Interfaces;
using PlateformeFormation.Infrastructure.Services;

namespace PlateformeFormation.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class QcmController : ControllerBase
    {
        private readonly IQcmRepository _qcmRepo;
        private readonly IModuleRepository _moduleRepo;
        private readonly IInscriptionRepository _inscriptionRepo;
        private readonly IModuleProgressionRepository _progressionRepo;
        private readonly AttestationService _attestationService;

        // Seuil de réussite : 60 % de bonnes réponses.
        private const double SeuilReussite = 0.60;

        public QcmController(
            IQcmRepository qcmRepo,
            IModuleRepository moduleRepo,
            IInscriptionRepository inscriptionRepo,
            IModuleProgressionRepository progressionRepo,
            AttestationService attestationService)
        {
            _qcmRepo = qcmRepo ?? throw new ArgumentNullException(nameof(qcmRepo));
            _moduleRepo = moduleRepo ?? throw new ArgumentNullException(nameof(moduleRepo));
            _inscriptionRepo = inscriptionRepo ?? throw new ArgumentNullException(nameof(inscriptionRepo));
            _progressionRepo = progressionRepo ?? throw new ArgumentNullException(nameof(progressionRepo));
            _attestationService = attestationService ?? throw new ArgumentNullException(nameof(attestationService));
        }

        // ── GET /api/Qcm/{moduleId}/questions ────────────────────────────────
        // Retourne les questions SANS EstCorrecte.
        // Utilisé par les apprenants pour passer le QCM.
        // Apprenants : doivent être inscrits à la formation parente.
        // Formateurs et Admins : accès libre sans inscription.
        [HttpGet("{moduleId}/questions")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<QuestionReadDto>>> GetQuestions(int moduleId)
        {
            try
            {
                int userId = GetUserId();
                int roleId = GetRoleId();

                var module = await _moduleRepo.GetByIdAsync(moduleId);
                if (module == null)
                    return NotFound($"Module #{moduleId} introuvable.");

                // Apprenants (rôle 3) : vérifier l'inscription
                if (roleId == 3 &&
                    !await _inscriptionRepo.IsAlreadyInscribedAsync(userId, module.FormationId))
                {
                    return StatusCode(403,
                        "Vous devez être inscrit à la formation pour accéder aux QCM de ce module.");
                }

                var qcmComplet = await _qcmRepo.GetQcmCompletByModuleIdAsync(moduleId);

                var result = qcmComplet
                    .OrderBy(q => q.Question.Ordre)
                    .Select(q => new QuestionReadDto
                    {
                        Id = q.Question.Id,
                        Ordre = q.Question.Ordre,
                        Texte = q.Question.Texte,
                        // EstCorrecte volontairement absent — ne jamais révéler avant soumission
                        Reponses = q.Reponses.Select(r => new ReponseReadDto
                        {
                            Id = r.Id,
                            Texte = r.Texte
                        }).ToList()
                    });

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex) { return Unauthorized(ex.Message); }
            catch (Exception ex)
            {
                return StatusCode(500,
                    $"Erreur lors de la récupération des questions (module #{moduleId}) : {ex.Message}");
            }
        }

        // ── GET /api/Qcm/{moduleId}/questions/admin ───────────────────────────
        // Retourne les questions AVEC EstCorrecte.
        // Réservé aux Formateurs (rôle 2) et Admins (rôle 1).
        // Utilisé exclusivement par GestionQcmPage pour afficher la bonne réponse.
        // Les apprenants n'ont jamais accès à cet endpoint.
        [HttpGet("{moduleId}/questions/admin")]
        [Authorize(Roles = "1,2")]
        public async Task<ActionResult<IEnumerable<QuestionAvecReponsesAdminDto>>> GetQuestionsAdmin(
            int moduleId)
        {
            try
            {
                var module = await _moduleRepo.GetByIdAsync(moduleId);
                if (module == null)
                    return NotFound($"Module #{moduleId} introuvable.");

                var qcmComplet = await _qcmRepo.GetQcmCompletByModuleIdAsync(moduleId);

                // ← EstCorrecte inclus ici — réservé admin/formateur
                var result = qcmComplet
                    .OrderBy(q => q.Question.Ordre)
                    .Select(q => new QuestionAvecReponsesAdminDto
                    {
                        Id = q.Question.Id,
                        Ordre = q.Question.Ordre,
                        Texte = q.Question.Texte,
                        Reponses = q.Reponses.Select(r => new ReponseAdminDto
                        {
                            Id = r.Id,
                            Texte = r.Texte,
                            EstCorrecte = r.EstCorrecte  // ← visible uniquement ici
                        }).ToList()
                    });

                return Ok(result);
            }
            catch (UnauthorizedAccessException ex) { return Unauthorized(ex.Message); }
            catch (Exception ex)
            {
                return StatusCode(500,
                    $"Erreur lors de la récupération des questions admin (module #{moduleId}) : {ex.Message}");
            }
        }

        // ── POST /api/Qcm/{moduleId}/questions ────────────────────────────────
        // Crée une question avec ses réponses. Réservé aux Formateurs et Admins.
        [HttpPost("{moduleId}/questions")]
        [Authorize(Roles = "1,2")]
        public async Task<ActionResult> CreateQuestion(
            int moduleId,
            [FromBody] QuestionCreateDto dto)
        {
            try
            {
                var module = await _moduleRepo.GetByIdAsync(moduleId);
                if (module == null)
                    return NotFound($"Module #{moduleId} introuvable.");

                if (string.IsNullOrWhiteSpace(dto.Texte))
                    return BadRequest("Le texte de la question est obligatoire.");

                if (dto.Reponses == null || dto.Reponses.Count < 2)
                    return BadRequest("Une question doit avoir au moins 2 réponses.");

                var reponsesNonVides = dto.Reponses
                    .Where(r => !string.IsNullOrWhiteSpace(r.Texte))
                    .ToList();

                if (reponsesNonVides.Count < 2)
                    return BadRequest("Au moins 2 réponses avec un texte non vide sont requises.");

                int nbCorrectes = reponsesNonVides.Count(r => r.EstCorrecte);
                if (nbCorrectes == 0)
                    return BadRequest("Marquez exactement une réponse comme correcte (EstCorrecte = true).");
                if (nbCorrectes > 1)
                    return BadRequest($"Une seule réponse correcte est autorisée. Vous en avez marqué {nbCorrectes}.");

                int ordre = dto.Ordre > 0
                    ? dto.Ordre
                    : await _qcmRepo.CountQuestionsAsync(moduleId) + 1;

                int questionId = await _qcmRepo.CreateQuestionAsync(new Question
                {
                    ModuleId = moduleId,
                    Texte = dto.Texte.Trim(),
                    Ordre = ordre
                });

                foreach (var rep in reponsesNonVides)
                {
                    await _qcmRepo.CreateReponseAsync(new Reponse
                    {
                        QuestionId = questionId,
                        Texte = rep.Texte.Trim(),
                        EstCorrecte = rep.EstCorrecte
                    });
                }

                return Ok($"Question créée (ID : {questionId}, ordre : {ordre}).");
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    $"Erreur lors de la création de la question (module #{moduleId}) : {ex.Message}");
            }
        }

        // ── PUT /api/Qcm/questions/{id} ───────────────────────────────────────
        // Modifie le texte et/ou l'ordre d'une question. Réservé aux Formateurs et Admins.
        [HttpPut("questions/{id}")]
        [Authorize(Roles = "1,2")]
        public async Task<ActionResult> UpdateQuestion(int id, [FromBody] QuestionUpdateDto dto)
        {
            try
            {
                var question = await _qcmRepo.GetQuestionByIdAsync(id);
                if (question == null)
                    return NotFound($"Question #{id} introuvable.");

                if (string.IsNullOrWhiteSpace(dto.Texte))
                    return BadRequest("Le texte de la question est obligatoire.");

                question.Texte = dto.Texte.Trim();
                if (dto.Ordre > 0) question.Ordre = dto.Ordre;

                await _qcmRepo.UpdateQuestionAsync(question);
                return Ok($"Question #{id} mise à jour.");
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    $"Erreur lors de la mise à jour de la question #{id} : {ex.Message}");
            }
        }

        // ── DELETE /api/Qcm/questions/{id} ────────────────────────────────────
        // Supprime une question et ses réponses (CASCADE SQL). Réservé aux Formateurs et Admins.
        [HttpDelete("questions/{id}")]
        [Authorize(Roles = "1,2")]
        public async Task<ActionResult> DeleteQuestion(int id)
        {
            try
            {
                var question = await _qcmRepo.GetQuestionByIdAsync(id);
                if (question == null)
                    return NotFound($"Question #{id} introuvable.");

                await _qcmRepo.DeleteQuestionAsync(id);
                return Ok($"Question #{id} et ses réponses supprimées.");
            }
            catch (Exception ex)
            {
                return StatusCode(500,
                    $"Erreur lors de la suppression de la question #{id} : {ex.Message}");
            }
        }

        // ── POST /api/Qcm/{moduleId}/valider ─────────────────────────────────
        // Correction côté serveur, enregistrement tentative, attestation si formation terminée.
        [HttpPost("{moduleId}/valider")]
        [Authorize]
        public async Task<ActionResult<ResultatQcmCompletDto>> ValiderQcm(
            int moduleId,
            [FromBody] SoumettreQcmDto dto)
        {
            try
            {
                int userId = GetUserId();

                var module = await _moduleRepo.GetByIdAsync(moduleId);
                if (module == null)
                    return NotFound($"Module #{moduleId} introuvable.");

                if (!await _inscriptionRepo.IsAlreadyInscribedAsync(userId, module.FormationId))
                    return StatusCode(403, "Vous devez être inscrit à la formation pour passer le QCM.");

                var questions = (await _qcmRepo.GetQuestionsByModuleIdAsync(moduleId)).ToList();
                if (!questions.Any())
                    return BadRequest("Ce module ne contient aucune question. Le QCM ne peut pas être soumis.");

                var reponsesRecues = dto.Reponses.ToDictionary(r => r.QuestionId, r => r.ReponseId);

                var manquantes = questions.Where(q => !reponsesRecues.ContainsKey(q.Id)).ToList();
                if (manquantes.Any())
                    return BadRequest($"{manquantes.Count} question(s) sans réponse. Répondez à toutes les questions avant de valider.");

                // Correction côté serveur — jamais côté client
                int score = 0;
                foreach (var question in questions)
                {
                    bool estCorrecte = await _qcmRepo.IsReponseCorrecteAsync(
                        question.Id, reponsesRecues[question.Id]);
                    if (estCorrecte) score++;
                }

                int total = questions.Count;
                bool reussi = (double)score / total >= SeuilReussite;
                int pourcentage = (int)Math.Round((double)score / total * 100);

                string message = reussi
                    ? $"Félicitations ! {score}/{total} ({pourcentage}%) — QCM réussi."
                    : $"Score : {score}/{total} ({pourcentage}%). Seuil de réussite : 60 %. Révisez et réessayez.";

                await _qcmRepo.CreateTentativeAsync(new TentativeQcm
                {
                    UtilisateurId = userId,
                    ModuleId = moduleId,
                    Score = score,
                    Total = total,
                    Reussi = reussi,
                    DateTentative = DateTime.Now
                });

                bool formationTerminee = false;
                if (await _progressionRepo.HasCompletedAllModulesAsync(userId, module.FormationId))
                {
                    await _inscriptionRepo.MarkAsCompletedAsync(userId, module.FormationId);
                    await _attestationService.CreerOuRecupererAttestationAsync(userId, module.FormationId);
                    formationTerminee = true;
                    message += " Formation terminée — votre attestation est disponible !";
                }

                return Ok(new ResultatQcmCompletDto
                {
                    Score = score,
                    Total = total,
                    Reussi = reussi,
                    Pourcentage = pourcentage,
                    Message = message,
                    FormationTerminee = formationTerminee
                });
            }
            catch (UnauthorizedAccessException ex) { return Unauthorized(ex.Message); }
            catch (Exception ex)
            {
                return StatusCode(500,
                    $"Erreur lors de la validation du QCM (module #{moduleId}) : {ex.Message}");
            }
        }

        // ── GET /api/Qcm/{moduleId}/tentatives ───────────────────────────────
        // Retourne l'historique des tentatives de l'utilisateur connecté.
        [HttpGet("{moduleId}/tentatives")]
        [Authorize]
        public async Task<ActionResult<IEnumerable<TentativeQcm>>> GetTentatives(int moduleId)
        {
            try
            {
                int userId = GetUserId();
                var tentatives = await _qcmRepo.GetTentativesByUserAndModuleAsync(userId, moduleId);
                return Ok(tentatives);
            }
            catch (UnauthorizedAccessException ex) { return Unauthorized(ex.Message); }
            catch (Exception ex)
            {
                return StatusCode(500,
                    $"Erreur lors de la récupération des tentatives (module #{moduleId}) : {ex.Message}");
            }
        }

        // ── Helpers privés ────────────────────────────────────────────────────

        private int GetUserId()
        {
            var claim = User.FindFirst(ClaimTypes.NameIdentifier)
                ?? throw new UnauthorizedAccessException("Token invalide : claim NameIdentifier manquant.");
            return int.Parse(claim.Value);
        }

        private int GetRoleId()
        {
            var claim = User.FindFirst(ClaimTypes.Role);
            return claim != null && int.TryParse(claim.Value, out int roleId) ? roleId : 0;
        }
    }
}
