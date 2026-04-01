using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class FeedbackQuestion
{
    public int QuestionId { get; set; }

    public string? QuestionText { get; set; }

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();
}
