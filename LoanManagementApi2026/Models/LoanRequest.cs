using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class LoanRequest
{
    public int RequestId { get; set; }

    public int? LoanId { get; set; }

    public int? AssignedOfficerId { get; set; }

    public string? Status { get; set; }

    public virtual LoanOfficer? AssignedOfficer { get; set; }

    public virtual Loan? Loan { get; set; }
}
