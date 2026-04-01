using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class Feedback
{
    public int FeedbackId { get; set; }

    public int? CustomerId { get; set; }

    public int? QuestionId { get; set; }

    public string? Answer { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual FeedbackQuestion? Question { get; set; }
}
