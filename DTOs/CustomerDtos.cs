namespace LoanManagementApi2026.DTOs
{
    public class ApplyLoanDto
    {
        public string LoanType { get; set; } = null!;
        public decimal Amount { get; set; }
        public int Duration { get; set; }
    }

    public class HelpReportDto
    {
        public string Message { get; set; } = null!;
    }

    public class AddFeedbackDto
    {
        public int QuestionId { get; set; }
        public string Answer { get; set; } = null!;
    }

    public class LoanRequestViewDto
    {
        public int RequestId { get; set; }
        public string LoanType { get; set; } = null!;
        public decimal Amount { get; set; }
        public string Status { get; set; } = null!;
        public DateTime? CreatedDate { get; set; }
    }
}
