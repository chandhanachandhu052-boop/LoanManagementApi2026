using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class BackgroundVerification
{
    public int VerificationId { get; set; }

    public int? LoanId { get; set; }

    public int? OfficerId { get; set; }

    public string? Status { get; set; }

    public string? Remarks { get; set; }

    public DateTime? VerifiedDate { get; set; }

    public virtual Loan? Loan { get; set; }

    public virtual LoanOfficer? Officer { get; set; }
}
