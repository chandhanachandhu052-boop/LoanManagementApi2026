using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class User
{
    public int UserId { get; set; }

    public string Name { get; set; } = null!;

    public string Email { get; set; } = null!;

    public string PasswordHash { get; set; } = null!;

    public int? RoleId { get; set; }

    public bool? IsApproved { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual Customer? Customer { get; set; }

    public virtual ICollection<HelpReport> HelpReports { get; set; } = new List<HelpReport>();

    public virtual LoanOfficer? LoanOfficer { get; set; }

    public virtual Role? Role { get; set; }
}
