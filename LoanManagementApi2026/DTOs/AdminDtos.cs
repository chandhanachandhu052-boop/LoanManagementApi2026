namespace LoanManagementApi2026.DTOs
{
    public class AssignVerificationDto
    {
        public int LoanId { get; set; }
        public int OfficerId { get; set; }
        public string Remarks { get; set; } = string.Empty;
    }

    public class UpdateHelpReportDto
    {
        public string Status { get; set; } = null!; // Closed, In Progress, etc.
    }

    public class CreateFeedbackQuestionDto
    {
        public string QuestionText { get; set; } = null!;
    }
}
