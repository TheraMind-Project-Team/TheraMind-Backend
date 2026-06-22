using Application.Interfaces;
using AutoMapper;
using DomainLayer.Contracts;
using DomainLayer.Enums;
using DomainLayer.Models;
using SharedDTO.DataTransferObjects;
using SharedDTO.DataTransferObjects.Avatar;
using System.Net.Http.Json;
using System.Text.Json;

namespace Service.Implementations
{
    public class AvatarService : IAvatarService
    {
        private readonly HttpClient _httpClient;
        private readonly IMapper _mapper;
        private readonly IUnitOfWork _unitOfWork;

        public AvatarService(HttpClient httpClient, IMapper mapper, IUnitOfWork unitOfWork)
        {
            _httpClient = httpClient;
            _mapper = mapper;
            _unitOfWork = unitOfWork;
        }

        public async Task<AvatarResponseDTO?> ProcessVoiceToAiAsync(AvatarRequestDTO request)
        {
            try
            {
                // ── LOG 1: تأكد من الـ sessionId الجايّ فعلاً من الـ Frontend
                Console.WriteLine($"[Avatar DEBUG] ▶ Incoming request.SessionId = {request.SessionId}");

                using var content = new MultipartFormDataContent();
                content.Add(new StringContent(request.SessionId.ToString()), "sessionId");

                if (request.VoiceFile != null && request.VoiceFile.Length > 0)
                {
                    var stream = request.VoiceFile.OpenReadStream();
                    var fileContent = new StreamContent(stream);
                    fileContent.Headers.ContentType = new System.Net.Http.Headers.MediaTypeHeaderValue("audio/wav");
                    content.Add(fileContent, "VoiceFile", request.VoiceFile.FileName);
                }
                else
                {
                    Console.WriteLine("[Avatar DEBUG] ⚠ VoiceFile is null or empty — Flask هيرجع السؤال الأول بس");
                }

                // إرسال الطلب للـ Flask
                var response = await _httpClient.PostAsync("analyze", content);

                // ── LOG 2: تأكد من الـ HTTP status نفسه
                Console.WriteLine($"[Avatar DEBUG] ▶ Flask response status = {(int)response.StatusCode} {response.StatusCode}");

                if (!response.IsSuccessStatusCode)
                {
                    var errBody = await response.Content.ReadAsStringAsync();
                    Console.WriteLine($"[Avatar ERROR] Flask returned non-success. Body: {errBody}");
                    return null;
                }

                // ── LOG 3: اطبع الـ raw JSON قبل أي deserialization
                var rawJson = await response.Content.ReadAsStringAsync();
                Console.WriteLine($"[Avatar DEBUG] ▶ Raw JSON from Flask:\n{rawJson}");

                var options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true };
                var integrationModel = JsonSerializer.Deserialize<AvatarIntegrationModel>(rawJson, options);

                if (integrationModel == null)
                {
                    Console.WriteLine("[Avatar ERROR] integrationModel == null بعد الـ deserialization!");
                    return null;
                }

                // ── LOG 4: اطبع أهم الحقول بعد الـ deserialization عشان تتأكد إنها اتقرت صح
                Console.WriteLine(
                    $"[Avatar DEBUG] ▶ Parsed: isSessionEnded={integrationModel.isSessionEnded}, " +
                    $"phqFinal={integrationModel.phqFinal}, severityDegree={integrationModel.severityDegree}, " +
                    $"ellieSpeechText(first80)={integrationModel.ellieSpeechText?.Substring(0, Math.Min(80, integrationModel.ellieSpeechText.Length))}");

                // 1. حفظ رسائل المريض والـ AI
                var messageRepo = _unitOfWork.Repository<RobotMessages>();

                if (!string.IsNullOrEmpty(integrationModel.patientTranscription))
                {
                    await messageRepo.AddAsync(new RobotMessages
                    {
                        RobotSessionId = request.SessionId,
                        SenderType = SenderType.Patient,
                        Text = integrationModel.patientTranscription,
                        CreatedAt = DateTime.UtcNow
                    });
                    Console.WriteLine($"[Avatar DEBUG] ▶ Patient message queued for RobotSessionId={request.SessionId}");
                }

                await messageRepo.AddAsync(new RobotMessages
                {
                    RobotSessionId = request.SessionId,
                    SenderType = SenderType.AI,
                    Text = integrationModel.ellieSpeechText,
                    CreatedAt = DateTime.UtcNow
                });
                Console.WriteLine($"[Avatar DEBUG] ▶ AI message queued for RobotSessionId={request.SessionId}");

                // 2. تحديث الجلسة إذا انتهت (بما في ذلك AiNote)
                if (integrationModel.isSessionEnded)
                {
                    Console.WriteLine("[Avatar DEBUG] ▶ Session ended → updating RobotSession...");

                    var sessionRepo = _unitOfWork.Repository<RobotSession>();
                    var session = await sessionRepo.GetByIdAsync(request.SessionId);

                    if (session != null)
                    {
                        session.Score = (double?)integrationModel.phqFinal;
                        session.Severity = integrationModel.severityDegree;
                        session.AiNote = integrationModel.aiNote;
                        session.Status = SessionStatus.Completed;
                        session.EndedAt = DateTime.UtcNow;

                        sessionRepo.Update(session);

                        Console.WriteLine(
                            $"[Avatar DEBUG] ✅ RobotSession #{session.Id} updated: " +
                            $"Score={session.Score}, Severity={session.Severity}");
                    }
                    else
                    {
                        // ⚠ ده بالظبط النقطة اللي لو طبعت، يبقى دي المشكلة:
                        // request.SessionId مش بيطابق أي RobotSession.Id حقيقي في الداتابيز
                        Console.WriteLine(
                            $"[Avatar ERROR] ❌ GetByIdAsync({request.SessionId}) رجّع NULL! " +
                            $"الجلسة دي مش موجودة في RobotSession، فالـ Score/Severity مش هيتسجلوا أبداً.");
                    }
                }

                // 3. تأكيد الحفظ في قاعدة البيانات
                var affectedRows = await _unitOfWork.SaveChangesAsync();
                Console.WriteLine($"[Avatar DEBUG] ▶ SaveChangesAsync affected {affectedRows} row(s)");

                return _mapper.Map<AvatarResponseDTO>(integrationModel);
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Avatar ERROR] Exception in ProcessVoiceToAiAsync: {ex}");
                return null;
            }
        }

        public async Task<int> CreateSessionAsync(CreateSessionRequestDTO request)
        {
            var newSession = new RobotSession
            {
                PatientId = request.PatientId,
                Title = request.Title,
                StartedAt = DateTime.UtcNow,
                Status = SessionStatus.Active
            };

            var repo = _unitOfWork.Repository<RobotSession>();
            await repo.AddAsync(newSession);
            await _unitOfWork.SaveChangesAsync();

            Console.WriteLine($"[Avatar DEBUG] ▶ CreateSessionAsync → new RobotSession.Id = {newSession.Id}");

            return newSession.Id;
        }

        public async Task<bool> ResetSessionAsync(int sessionId)
        {
            var content = JsonContent.Create(new { sessionId = sessionId.ToString() });
            var response = await _httpClient.PostAsync("reset", content);
            return response.IsSuccessStatusCode;
        }
    }
}