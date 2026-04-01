using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class LoanOfficer
{
    public int OfficerId { get; set; }

    public int? UserId { get; set; }

    public int? Experience { get; set; }

    public bool? IsApproved { get; set; }

    public virtual ICollection<BackgroundVerification> BackgroundVerifications { get; set; } = new List<BackgroundVerification>();

    public virtual ICollection<LoanRequest> LoanRequests { get; set; } = new List<LoanRequest>();

    public virtual ICollection<LoanVerification> LoanVerifications { get; set; } = new List<LoanVerification>();

    public virtual User? User { get; set; }
}
