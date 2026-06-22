using Application.Interfaces;
using DomainLayer.Contracts;
using DomainLayer.Enums;
using DomainLayer.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SharedDTO.DataTransferObjects.Avatar;
using System.Security.Claims;

[ApiController]
[Route("api/[controller]")]
public class AvatarController : ControllerBase
{
    private readonly IAvatarService _avatarService;
    private readonly IUnitOfWork _unitOfWork;

    public AvatarController(IAvatarService avatarService, IUnitOfWork unitOfWork)
    {
        _avatarService = avatarService;
        _unitOfWork = unitOfWork;
    }

    [HttpPost("analyze-voice")]
    public async Task<IActionResult> AnalyzeVoice([FromForm] AvatarRequestDTO request)
    {
        var response = await _avatarService.ProcessVoiceToAiAsync(request);
        if (response == null)
            return StatusCode(502, new { message = "تعذّر الاتصال بسيرفر الذكاء الاصطناعي أو فشل حفظ البيانات." });

        return Ok(response);
    }

    [HttpPost("reset-session")]
    public async Task<IActionResult> ResetSession([FromBody] int sessionId)
    {
        var success = await _avatarService.ResetSessionAsync(sessionId);
        if (!success)
            return StatusCode(502, new { message = "فشل reset الجلسة في Flask." });

        return Ok(new { message = "تم إعادة ضبط الجلسة بنجاح." });
    }

    [Authorize]
    [HttpPost("create-session")]
    public async Task<IActionResult> CreateSession()
    {
        try
        {
            var patientIdClaim = User.FindFirst("userId")?.Value;

            if (string.IsNullOrEmpty(patientIdClaim))
            {
                return Unauthorized(new { message = "فشل التعرف على هوية المريض، التوكن لا يحتوي على userId." });
            }

            int patientId = int.Parse(patientIdClaim);

            var request = new CreateSessionRequestDTO { PatientId = patientId, Title = "New Video Session" };
            var sessionId = await _avatarService.CreateSessionAsync(request);

            return Ok(new { sessionId });
        }
        catch (Exception ex)
        {
            var innerMessage = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
            return StatusCode(500, new { message = "خطأ أثناء إنشاء الجلسة", detail = innerMessage });
        }
    }

    [HttpGet("history")]
    [Authorize]
    public async Task<IActionResult> GetPatientHistory()
    {
        var patientIdClaim = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(patientIdClaim)) return Unauthorized(new { message = "Invalid Token" });

        int patientId = int.Parse(patientIdClaim);

        var sessions = await _unitOfWork.Repository<RobotSession>()
            .FindAsync(s => s.PatientId == patientId && s.Status == SessionStatus.Completed);

        var history = sessions
            .OrderByDescending(s => s.Id)
            .Select(s =>
            {
                double score = s.Score ?? 0;
                string degree = !string.IsNullOrWhiteSpace(s.Severity)
                    ? s.Severity
                    : GetSeverityFromScore(score);

                return new
                {
                    id = s.Id,
                    startedAt = s.StartedAt,
                    endedAt = s.EndedAt,
                    scorePercent = Math.Round((score / 24) * 100, 1),
                    score = Math.Round(score, 1),
                    degree = degree,
                    finalReportText = s.AiNote
                };
            })
            .ToList();

        return Ok(history);
    }

    /// <summary>
    /// تفاصيل جلسة واحدة بالكامل — بيانات المريض + السكور + الدرجة + الملاحظة + الـ transcript الكامل.
    /// مُستخدمة في صفحة ReportDetails لما المستخدم يدوس "View" على تقرير معين.
    /// </summary>
    [HttpGet("report/{id}")]
    [Authorize]
    public async Task<IActionResult> GetReportDetails(int id)
    {
        var patientIdClaim = User.FindFirst("userId")?.Value;
        if (string.IsNullOrEmpty(patientIdClaim)) return Unauthorized(new { message = "Invalid Token" });

        int patientId = int.Parse(patientIdClaim);

        // هات الجلسة بشرط إنها تخص نفس المريض اللي عامل login —
        // عشان محدش يقدر يجيب تقرير مريض تاني بمجرد ما يغيّر رقم الـ id في الـ URL
        var session = await _unitOfWork.Repository<RobotSession>().GetByIdAsync(id);

        if (session == null || session.PatientId != patientId)
            return NotFound(new { message = "التقرير غير موجود أو لا يخص هذا المستخدم." });

        // هات بيانات المريض (الاسم، العمر، الإيميل، إلخ) من جدول Patients
        var patient = await _unitOfWork.Repository<Patient>().GetByIdAsync(patientId);

        // هات كل رسائل الجلسة دي مرتبة بالتاريخ، عشان نقدر نبني transcript كامل لو احتجناه
        var messages = await _unitOfWork.Repository<RobotMessages>()
            .FindAsync(m => m.RobotSessionId == id);

        var orderedMessages = messages
            .OrderBy(m => m.CreatedAt)
            .Select(m => new
            {
                sender = m.SenderType.ToString(),
                text = m.Text,
                createdAt = m.CreatedAt
            })
            .ToList();

        double score = session.Score ?? 0;
        string degree = !string.IsNullOrWhiteSpace(session.Severity)
            ? session.Severity
            : GetSeverityFromScore(score);

        var result = new
        {
            id = session.Id,
            startedAt = session.StartedAt,
            endedAt = session.EndedAt,
            score = Math.Round(score, 1),
            scorePercent = Math.Round((score / 24) * 100, 1),
            // PHQ-8 الحد الأقصى للسكور هو 24 (8 أسئلة × أقصى درجة 3) —
            // غيّرها هنا لو الـ scale عندك مختلف (مثلاً PHQ-9 بيبقى 27)
            maxScore = 24,
            degree = degree,
            aiNote = session.AiNote,

            fullName = patient != null ? $"{patient.FName} {patient.LName}".Trim() : "غير معروف",
            age = patient != null
                ? DateTime.UtcNow.Year - patient.BirthDate.Year
                : (int?)null,
            gender = patient?.Gender.ToString(),
            email = patient?.Email,
            phone = patient?.PhoneNumber,

            transcript = orderedMessages
        };

        return Ok(result);
    }

    /// <summary>
    /// نفس منطق get_severity_description في Flask (PHQ-8 thresholds):
    /// 0-4 Minimal, 5-9 Mild, 10-14 Moderate, 15-19 Moderately severe, 20+ Severe.
    /// </summary>
    private static string GetSeverityFromScore(double score)
    {
        if (score <= 4) return "Minimal or none";
        if (score <= 9) return "Mild";
        if (score <= 14) return "Moderate";
        if (score <= 19) return "Moderately severe";
        return "Severe";
    }
}