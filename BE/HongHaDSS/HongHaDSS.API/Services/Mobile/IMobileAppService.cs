using HongHaDSS.API.DTOs.Mobile;

namespace HongHaDSS.API.Services.Mobile;

/// <summary>
/// Toàn bộ nghiệp vụ backend thật cho app mobile EduForecast, thay thế
/// FE/EduForecast/lib/services/mock_data_service.dart. Mỗi method tương ứng
/// 1 endpoint trong FE/EduForecast/docs/api-contracts.md (số thứ tự ghi trong XML doc).
/// </summary>
public interface IMobileAppService
{
    /// <summary>#1 POST /auth/login</summary>
    Task<MobileLoginResponse> LoginAsync(string username, string password);

    /// <summary>#2 GET /students/{id}/summary</summary>
    Task<MobileStudentSummaryResponse> GetStudentSummaryAsync(string studentId);

    /// <summary>#3 GET /students/{id}/current-courses</summary>
    Task<List<MobileSimCourseDto>> GetCurrentCoursesAsync(string studentId);

    /// <summary>#4 GET /students/{id}/roadmap</summary>
    Task<List<MobileCourseSuggestionDto>> GetRecommendedCoursesAsync(string studentId);

    /// <summary>#5 GET /students/{id}/prerequisite-tree</summary>
    Task<List<MobilePrerequisiteNodeDto>> GetPrerequisiteTreeAsync(string studentId);

    /// <summary>#6 GET /students/{id}/transcript</summary>
    Task<MobileStudentDetailDto> GetTranscriptHistoryAsync(string studentId);

    /// <summary>#7 POST /roadmap/{studentId}/submit</summary>
    Task<MobileRoadmapSubmissionDto> SubmitRoadmapAsync(string studentId, List<string> courseIds);

    /// <summary>#8 GET /students/{id}/roadmap/submission</summary>
    Task<MobileRoadmapSubmissionDto?> GetMySubmissionAsync(string studentId);

    /// <summary>#9 GET /advisor/{id}/submissions?status=submitted</summary>
    Task<List<MobileRoadmapSubmissionDto>> GetPendingSubmissionsAsync(string advisorId);

    /// <summary>#10 POST /roadmap/submissions/{id}/approve</summary>
    Task ApproveSubmissionAsync(string submissionId);

    /// <summary>#11 POST /roadmap/submissions/{id}/reject</summary>
    Task RejectSubmissionAsync(string submissionId, string note);

    /// <summary>#12 GET /classes/{id}/students ('ALL' = tất cả lớp phụ trách)</summary>
    Task<List<MobileStudentDto>> GetStudentsByClassAsync(string classId);

    /// <summary>#13 GET /students/{id}/detail</summary>
    Task<MobileStudentDetailDto> GetStudentDetailAsync(string studentId);

    /// <summary>#14 GET /students/{id}/risk-factors</summary>
    Task<List<MobileRiskFactorDto>> GetRiskFactorsAsync(string studentId);

    /// <summary>#15 POST /appointments</summary>
    Task<MobileAppointmentDto> CreateAppointmentAsync(string studentId, DateTime date, string slot, string note);

    /// <summary>#16 GET /advisor/{id}/appointments?status=confirmed</summary>
    Task<List<MobileAppointmentDto>> GetPendingAppointmentsAsync(string advisorId);

    /// <summary>#20 GET /advisor/{id}/roadmap-aggregate</summary>
    Task<MobileRoadmapAggregateDto> GetRoadmapAggregateAsync(string advisorId);

    /// <summary>#21 POST /advisor/{id}/roadmap-aggregate/submit</summary>
    Task<MobileAggregateSendResultDto> SubmitRoadmapAggregateAsync(string advisorId, MobileSubmitAggregateRequest request);

    /// <summary>#17 POST /notifications/send</summary>
    Task<MobileSendBulkResultDto> SendBulkNotificationAsync(MobileSendBulkNotificationRequest request);

    /// <summary>#18 GET /users/{id}/notifications</summary>
    Task<List<MobileNotificationItemDto>> GetNotificationsAsync(string userId);

    /// <summary>#19 PUT /notifications/{id}/read</summary>
    Task MarkNotificationReadAsync(string notificationId);
}
