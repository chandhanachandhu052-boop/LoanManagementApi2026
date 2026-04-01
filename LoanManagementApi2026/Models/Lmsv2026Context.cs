using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace LoanManagementApi2026.Models;

public partial class Lmsv2026Context : DbContext
{
    public Lmsv2026Context()
    {
    }

    public Lmsv2026Context(DbContextOptions<Lmsv2026Context> options)
        : base(options)
    {
    }

    public virtual DbSet<BackgroundVerification> BackgroundVerifications { get; set; }

    public virtual DbSet<Customer> Customers { get; set; }

    public virtual DbSet<Feedback> Feedbacks { get; set; }

    public virtual DbSet<FeedbackQuestion> FeedbackQuestions { get; set; }

    public virtual DbSet<HelpReport> HelpReports { get; set; }

    public virtual DbSet<Loan> Loans { get; set; }

    public virtual DbSet<LoanOfficer> LoanOfficers { get; set; }

    public virtual DbSet<LoanRequest> LoanRequests { get; set; }

    public virtual DbSet<LoanVerification> LoanVerifications { get; set; }

    public virtual DbSet<Role> Roles { get; set; }

    public virtual DbSet<User> Users { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<BackgroundVerification>(entity =>
        {
            entity.HasKey(e => e.VerificationId).HasName("PK__Backgrou__306D4907390FC272");

            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VerifiedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Loan).WithMany(p => p.BackgroundVerifications)
                .HasForeignKey(d => d.LoanId)
                .HasConstraintName("FK__Backgroun__LoanI__52593CB8");

            entity.HasOne(d => d.Officer).WithMany(p => p.BackgroundVerifications)
                .HasForeignKey(d => d.OfficerId)
                .HasConstraintName("FK__Backgroun__Offic__534D60F1");
        });

        modelBuilder.Entity<Customer>(entity =>
        {
            entity.HasKey(e => e.CustomerId).HasName("PK__Customer__A4AE64D8D1ABC47F");

            entity.HasIndex(e => e.UserId, "UQ__Customer__1788CC4DC6E6216C").IsUnique();

            entity.Property(e => e.Address)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Income).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.Phone)
                .HasMaxLength(15)
                .IsUnicode(false);

            entity.HasOne(d => d.User).WithOne(p => p.Customer)
                .HasForeignKey<Customer>(d => d.UserId)
                .HasConstraintName("FK__Customers__UserI__3F466844");
        });

        modelBuilder.Entity<Feedback>(entity =>
        {
            entity.HasKey(e => e.FeedbackId).HasName("PK__Feedback__6A4BEDD6F28C612D");

            entity.ToTable("Feedback");

            entity.Property(e => e.Answer)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Customer).WithMany(p => p.Feedbacks)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Feedback__Custom__60A75C0F");

            entity.HasOne(d => d.Question).WithMany(p => p.Feedbacks)
                .HasForeignKey(d => d.QuestionId)
                .HasConstraintName("FK__Feedback__Questi__619B8048");
        });

        modelBuilder.Entity<FeedbackQuestion>(entity =>
        {
            entity.HasKey(e => e.QuestionId).HasName("PK__Feedback__0DC06FAC3D71234A");

            entity.Property(e => e.QuestionText)
                .HasMaxLength(255)
                .IsUnicode(false);
        });

        modelBuilder.Entity<HelpReport>(entity =>
        {
            entity.HasKey(e => e.HelpId).HasName("PK__HelpRepo__90E322CE9326D045");

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Message)
                .HasMaxLength(500)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Open");

            entity.HasOne(d => d.User).WithMany(p => p.HelpReports)
                .HasForeignKey(d => d.UserId)
                .HasConstraintName("FK__HelpRepor__UserI__5BE2A6F2");
        });

        modelBuilder.Entity<Loan>(entity =>
        {
            entity.HasKey(e => e.LoanId).HasName("PK__Loans__4F5AD457639C23D1");

            entity.Property(e => e.Amount).HasColumnType("decimal(12, 2)");
            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.InterestRate).HasColumnType("decimal(5, 2)");
            entity.Property(e => e.LoanType)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.Customer).WithMany(p => p.Loans)
                .HasForeignKey(d => d.CustomerId)
                .HasConstraintName("FK__Loans__CustomerI__48CFD27E");
        });

        modelBuilder.Entity<LoanOfficer>(entity =>
        {
            entity.HasKey(e => e.OfficerId).HasName("PK__LoanOffi__2E65577ACEDD1543");

            entity.HasIndex(e => e.UserId, "UQ__LoanOffi__1788CC4D86D12409").IsUnique();

            entity.Property(e => e.IsApproved).HasDefaultValue(false);

            entity.HasOne(d => d.User).WithOne(p => p.LoanOfficer)
                .HasForeignKey<LoanOfficer>(d => d.UserId)
                .HasConstraintName("FK__LoanOffic__UserI__440B1D61");
        });

        modelBuilder.Entity<LoanRequest>(entity =>
        {
            entity.HasKey(e => e.RequestId).HasName("PK__LoanRequ__33A8517A5EF1DAC0");

            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false)
                .HasDefaultValue("Pending");

            entity.HasOne(d => d.AssignedOfficer).WithMany(p => p.LoanRequests)
                .HasForeignKey(d => d.AssignedOfficerId)
                .HasConstraintName("FK__LoanReque__Assig__4D94879B");

            entity.HasOne(d => d.Loan).WithMany(p => p.LoanRequests)
                .HasForeignKey(d => d.LoanId)
                .HasConstraintName("FK__LoanReque__LoanI__4CA06362");
        });

        modelBuilder.Entity<LoanVerification>(entity =>
        {
            entity.HasKey(e => e.LoanVerificationId).HasName("PK__LoanVeri__E1F7A990EEA0A9D5");

            entity.Property(e => e.Remarks)
                .HasMaxLength(255)
                .IsUnicode(false);
            entity.Property(e => e.Status)
                .HasMaxLength(50)
                .IsUnicode(false);
            entity.Property(e => e.VerifiedDate).HasColumnType("datetime");

            entity.HasOne(d => d.Loan).WithMany(p => p.LoanVerifications)
                .HasForeignKey(d => d.LoanId)
                .HasConstraintName("FK__LoanVerif__LoanI__5629CD9C");

            entity.HasOne(d => d.Officer).WithMany(p => p.LoanVerifications)
                .HasForeignKey(d => d.OfficerId)
                .HasConstraintName("FK__LoanVerif__Offic__571DF1D5");
        });

        modelBuilder.Entity<Role>(entity =>
        {
            entity.HasKey(e => e.RoleId).HasName("PK__Roles__8AFACE1A275B6FA9");

            entity.Property(e => e.RoleName)
                .HasMaxLength(50)
                .IsUnicode(false);
        });

        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.UserId).HasName("PK__Users__1788CC4C140F5EBB");

            entity.HasIndex(e => e.Email, "UQ__Users__A9D10534566CE66C").IsUnique();

            entity.Property(e => e.CreatedDate)
                .HasDefaultValueSql("(getdate())")
                .HasColumnType("datetime");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.IsApproved).HasDefaultValue(false);
            entity.Property(e => e.Name)
                .HasMaxLength(100)
                .IsUnicode(false);
            entity.Property(e => e.PasswordHash)
                .HasMaxLength(255)
                .IsUnicode(false);

            entity.HasOne(d => d.Role).WithMany(p => p.Users)
                .HasForeignKey(d => d.RoleId)
                .HasConstraintName("FK__Users__RoleId__3B75D760");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
