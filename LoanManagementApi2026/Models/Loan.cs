using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class Loan
{
    public int LoanId { get; set; }

    public int? CustomerId { get; set; }

    public string? LoanType { get; set; }

    public decimal? Amount { get; set; }

    public decimal? InterestRate { get; set; }

    public int? Duration { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual ICollection<BackgroundVerification> BackgroundVerifications { get; set; } = new List<BackgroundVerification>();

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<LoanRequest> LoanRequests { get; set; } = new List<LoanRequest>();

    public virtual ICollection<LoanVerification> LoanVerifications { get; set; } = new List<LoanVerification>();
}
