using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ngo_project_for_e_project.Models
{
    public class User
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string FullName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required]
        public string PasswordHash { get; set; } = string.Empty;

        [MaxLength(30)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(20)]
        public string Gender { get; set; } = "Not Specified";

        public DateTime? DateOfBirth { get; set; }

        [MaxLength(255)]
        public string Address { get; set; } = string.Empty;

        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Country { get; set; } = "United States";

        [MaxLength(100)]
        public string Occupation { get; set; } = string.Empty;

        [MaxLength(150)]
        public string Company { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Designation { get; set; } = string.Empty;

        [Required, MaxLength(50)]
        public string Role { get; set; } = "User";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public bool IsActive { get; set; } = true;
        public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
        public virtual ICollection<ProgrammeInterest> ProgrammeInterests { get; set; } = new List<ProgrammeInterest>();
        public virtual ICollection<Query> Queries { get; set; } = new List<Query>();
    }
    public class Cause
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Slug { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Category { get; set; } = "General";

        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [Column(TypeName = "decimal(18,2)")]
        public decimal TargetAmount { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal RaisedAmount { get; set; }

        [MaxLength(100)]
        public string SuggestedAmounts { get; set; } = "25,50,100,250";

        public bool IsActive { get; set; } = true;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<Donation> Donations { get; set; } = new List<Donation>();
    }
    public class Donation
    {
        [Key]
        public int Id { get; set; }

        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public int CauseId { get; set; }
        [ForeignKey("CauseId")]
        public virtual Cause? Cause { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        public DateTime DonationDate { get; set; } = DateTime.UtcNow;

        [Required, MaxLength(150)]
        public string DonorName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string DonorEmail { get; set; } = string.Empty;

        [MaxLength(30)]
        public string DonorPhone { get; set; } = string.Empty;

        [MaxLength(255)]
        public string DonorAddress { get; set; } = string.Empty;

        [MaxLength(50)]
        public string PaymentStatus { get; set; } = "Completed";

        [MaxLength(100)]
        public string TransactionId { get; set; } = string.Empty;

        public string? Note { get; set; }

        public virtual PaymentTransaction? PaymentTransaction { get; set; }
    }
    public class PaymentTransaction
    {
        [Key]
        public int Id { get; set; }

        public int DonationId { get; set; }
        [ForeignKey("DonationId")]
        public virtual Donation? Donation { get; set; }

        [Required, MaxLength(100)]
        public string TransactionId { get; set; } = string.Empty;

        [MaxLength(30)]
        public string CardType { get; set; } = "Credit";

        [Required, MaxLength(150)]
        public string CardHolderName { get; set; } = string.Empty;

        [Required, MaxLength(30)]
        public string MaskedCardNumber { get; set; } = string.Empty;

        [Required, MaxLength(10)]
        public string Last4Digits { get; set; } = string.Empty;

        public int ExpiryMonth { get; set; }

        public int ExpiryYear { get; set; }

        [Column(TypeName = "decimal(18,2)")]
        public decimal Amount { get; set; }

        [MaxLength(50)]
        public string Status { get; set; } = "Success";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
    public class Ngo
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string LogoUrl { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [MaxLength(100)]
        public string ContactPerson { get; set; } = string.Empty;

        [EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(100)]
        public string City { get; set; } = string.Empty;

        [MaxLength(255)]
        public string Website { get; set; } = string.Empty;

        public int EstablishedYear { get; set; } = 2015;

        public bool IsApproved { get; set; } = true;
    }
    public class Partner
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Name { get; set; } = string.Empty;

        [MaxLength(500)]
        public string LogoUrl { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Category { get; set; } = "Corporate";

        [MaxLength(255)]
        public string Website { get; set; } = string.Empty;

        public string Description { get; set; } = string.Empty;

        public DateTime PartnershipDate { get; set; } = DateTime.UtcNow;
    }
    public class Programme
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(250)]
        public string Title { get; set; } = string.Empty;

        [Required]
        public string Description { get; set; } = string.Empty;

        [MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Category { get; set; } = "Education";

        public DateTime Date { get; set; } = DateTime.UtcNow.AddDays(7);

        [MaxLength(250)]
        public string Venue { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Upcoming";

        public int MaxParticipants { get; set; } = 100;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<ProgrammeInterest> Interests { get; set; } = new List<ProgrammeInterest>();
    }
    public class ProgrammeInterest
    {
        [Key]
        public int Id { get; set; }

        public int ProgrammeId { get; set; }
        [ForeignKey("ProgrammeId")]
        public virtual Programme? Programme { get; set; }

        public int UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        public DateTime InterestedAt { get; set; } = DateTime.UtcNow;

        [MaxLength(500)]
        public string? Notes { get; set; }
    }
    public class GalleryItem
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [Required, MaxLength(500)]
        public string ImageUrl { get; set; } = string.Empty;

        [MaxLength(500)]
        public string Caption { get; set; } = string.Empty;

        [MaxLength(100)]
        public string Category { get; set; } = "Education";

        public DateTime UploadedAt { get; set; } = DateTime.UtcNow;
    }
    public class Query
    {
        [Key]
        public int Id { get; set; }

        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [Required, MaxLength(250)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Status { get; set; } = "Pending";

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public virtual ICollection<QueryReply> Replies { get; set; } = new List<QueryReply>();
    }
    public class QueryReply
    {
        [Key]
        public int Id { get; set; }

        public int QueryId { get; set; }
        [ForeignKey("QueryId")]
        public virtual Query? Query { get; set; }

        [Required]
        public string ReplyText { get; set; } = string.Empty;

        [MaxLength(150)]
        public string RepliedByAdminName { get; set; } = "Administrator";

        public DateTime RepliedAt { get; set; } = DateTime.UtcNow;
    }
    public class ContactMessage
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Name { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string Email { get; set; } = string.Empty;

        [MaxLength(50)]
        public string Phone { get; set; } = string.Empty;

        [MaxLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required]
        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        public bool IsRead { get; set; } = false;
    }
    public class AboutPage
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string Slug { get; set; } = string.Empty;

        [Required, MaxLength(200)]
        public string Title { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Subtitle { get; set; } = string.Empty;

        [Required]
        public string Content { get; set; } = string.Empty;

        public DateTime LastUpdated { get; set; } = DateTime.UtcNow;
    }
    public class HelpArticle
    {
        [Key]
        public int Id { get; set; }

        [MaxLength(100)]
        public string Category { get; set; } = "Donations";

        [Required, MaxLength(300)]
        public string Question { get; set; } = string.Empty;

        [Required]
        public string Answer { get; set; } = string.Empty;

        public int SortOrder { get; set; } = 0;

        public bool IsActive { get; set; } = true;
    }
    public class InvitationLog
    {
        [Key]
        public int Id { get; set; }

        public int? UserId { get; set; }
        [ForeignKey("UserId")]
        public virtual User? User { get; set; }

        [Required, MaxLength(150)]
        public string InviterName { get; set; } = string.Empty;

        [Required, EmailAddress, MaxLength(150)]
        public string InviteeEmail { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public DateTime SentAt { get; set; } = DateTime.UtcNow;

        [MaxLength(50)]
        public string Status { get; set; } = "Sent";
    }
    public class SiteSetting
    {
        [Key]
        public int Id { get; set; }

        [Required, MaxLength(100)]
        public string SettingKey { get; set; } = string.Empty;

        public string SettingValue { get; set; } = string.Empty;

        [MaxLength(250)]
        public string Description { get; set; } = string.Empty;
    }
}


