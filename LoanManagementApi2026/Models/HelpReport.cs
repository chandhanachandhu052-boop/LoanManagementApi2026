using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class HelpReport
{
    public int HelpId { get; set; }

    public int? UserId { get; set; }

    public string? Message { get; set; }

    public string? Status { get; set; }

    public DateTime? CreatedDate { get; set; }

    public virtual User? User { get; set; }
}
