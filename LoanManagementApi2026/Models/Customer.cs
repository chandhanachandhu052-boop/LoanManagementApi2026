using System;
using System.Collections.Generic;

namespace LoanManagementApi2026.Models;

public partial class Customer
{
    public int CustomerId { get; set; }

    public int? UserId { get; set; }

    public string? Address { get; set; }

    public string? Phone { get; set; }

    public decimal? Income { get; set; }

    public virtual ICollection<Feedback> Feedbacks { get; set; } = new List<Feedback>();

    public virtual ICollection<Loan> Loans { get; set; } = new List<Loan>();

    public virtual User? User { get; set; }
}
