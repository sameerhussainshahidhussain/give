using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace ngo_project_for_e_project.Models
{
    public class LoginViewModel
    {
        [Required(ErrorMessage = "Email or Username is required")]
        [Display(Name = "Email or Username")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Display(Name = "Remember my session")]
        public bool RememberMe { get; set; } = false;

        public string? ReturnUrl { get; set; }
    }

    public class RegisterViewModel
    {
        [Required(ErrorMessage = "Full Name is required")]
        [StringLength(100, ErrorMessage = "Full Name cannot exceed 100 characters")]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Email address is required")]
        [EmailAddress(ErrorMessage = "Please enter a valid email address")]
        [Display(Name = "Email Address")]
        public string Email { get; set; } = string.Empty;

        [Required(ErrorMessage = "Password is required")]
        [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be at least 6 characters")]
        [DataType(DataType.Password)]
        public string Password { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please confirm your password")]
        [DataType(DataType.Password)]
        [Compare("Password", ErrorMessage = "Passwords do not match")]
        [Display(Name = "Confirm Password")]
        public string ConfirmPassword { get; set; } = string.Empty;

        [Required(ErrorMessage = "Phone number is required")]
        [Phone(ErrorMessage = "Please enter a valid phone number")]
        [Display(Name = "Phone Number")]
        public string Phone { get; set; } = string.Empty;

        [Display(Name = "Gender")]
        public string Gender { get; set; } = "Male";

        [DataType(DataType.Date)]
        [Display(Name = "Date of Birth")]
        public DateTime? DateOfBirth { get; set; }

        [Required(ErrorMessage = "Address is required for audit & tax receipts")]
        [Display(Name = "Address")]
        public string Address { get; set; } = string.Empty;

        [Required(ErrorMessage = "City is required")]
        public string City { get; set; } = string.Empty;

        [Required(ErrorMessage = "Country is required")]
        public string Country { get; set; } = "United States";

        [Required(ErrorMessage = "Occupation is required")]
        [Display(Name = "Occupation")]
        public string Occupation { get; set; } = string.Empty;

        [Display(Name = "Company / Organisation")]
        public string Company { get; set; } = string.Empty;

        [Display(Name = "Designation / Role")]
        public string Designation { get; set; } = string.Empty;
    }

    public class EditProfileViewModel
    {
        [Required, StringLength(100)]
        [Display(Name = "Full Name")]
        public string FullName { get; set; } = string.Empty;

        [Display(Name = "Email Address (Read Only)")]
        public string Email { get; set; } = string.Empty;

        [Required, Phone]
        public string Phone { get; set; } = string.Empty;

        public string Gender { get; set; } = string.Empty;

        [DataType(DataType.Date)]
        public DateTime? DateOfBirth { get; set; }

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        [Required]
        public string Country { get; set; } = string.Empty;

        [Required]
        public string Occupation { get; set; } = string.Empty;

        public string Company { get; set; } = string.Empty;

        public string Designation { get; set; } = string.Empty;
    }

    public class ChangePasswordViewModel
    {
        [Required, DataType(DataType.Password)]
        public string CurrentPassword { get; set; } = string.Empty;

        [Required, StringLength(100, MinimumLength = 6), DataType(DataType.Password)]
        public string NewPassword { get; set; } = string.Empty;

        [Required, DataType(DataType.Password), Compare("NewPassword", ErrorMessage = "Passwords do not match")]
        public string ConfirmNewPassword { get; set; } = string.Empty;
    }

    public class DonateViewModel
    {
        [Required(ErrorMessage = "Please select a Cause")]
        [Display(Name = "Select Cause")]
        public int CauseId { get; set; }

        [Required(ErrorMessage = "Please select or enter an amount")]
        [Range(1, 1000000, ErrorMessage = "Donation amount must be at least $1")]
        public decimal Amount { get; set; }

        [Required(ErrorMessage = "Donor full name is required")]
        [Display(Name = "Full Name")]
        public string DonorName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Donor email is required")]
        [EmailAddress(ErrorMessage = "Valid email is required for receipt delivery")]
        [Display(Name = "Email Address")]
        public string DonorEmail { get; set; } = string.Empty;

        public string? DonorPhone { get; set; }

        public string? DonorAddress { get; set; }

        public string? Note { get; set; }

        [Required(ErrorMessage = "Select Card Type")]
        [Display(Name = "Card Type")]
        public string CardType { get; set; } = "Credit";

        [Required(ErrorMessage = "Name on card is required")]
        [Display(Name = "Cardholder Name")]
        public string CardHolderName { get; set; } = string.Empty;

        [Required(ErrorMessage = "Card number is required")]
        [RegularExpression(@"^(\d{4}[ -]?){3}\d{4}$", ErrorMessage = "Card number must be 16 digits")]
        [Display(Name = "Card Number")]
        public string CardNumber { get; set; } = string.Empty;

        [Required(ErrorMessage = "Expiry month is required")]
        [Range(1, 12, ErrorMessage = "Expiry month must be between 1 and 12")]
        [Display(Name = "Expiry Month")]
        public int ExpiryMonth { get; set; } = DateTime.Now.Month;

        [Required(ErrorMessage = "Expiry year is required")]
        [Display(Name = "Expiry Year")]
        public int ExpiryYear { get; set; } = DateTime.Now.Year + 1;

        [Required(ErrorMessage = "CVV is required")]
        [RegularExpression(@"^\d{3,4}$", ErrorMessage = "CVV must be 3 or 4 digits")]
        [Display(Name = "CVV Security Code")]
        public string CVV { get; set; } = string.Empty;
    }

    public class DonationReceiptViewModel
    {
        public int DonationId { get; set; }
        public string TransactionId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public DateTime DonationDate { get; set; }
        public string CauseTitle { get; set; } = string.Empty;
        public string DonorName { get; set; } = string.Empty;
        public string DonorEmail { get; set; } = string.Empty;
        public string DonorAddress { get; set; } = string.Empty;
        public string MaskedCardNumber { get; set; } = string.Empty;
        public string CardType { get; set; } = string.Empty;
        public string Status { get; set; } = "Completed";
    }

    public class InviteFriendsViewModel
    {
        [Required(ErrorMessage = "Please enter at least one email address")]
        [Display(Name = "Friend Email Addresses (Comma separated)")]
        public string Emails { get; set; } = string.Empty;

        [Display(Name = "Personal Message")]
        public string Message { get; set; } = "I just supported Give-AID to make a difference in lives around the world. Join me in supporting this noble mission!";
    }

    public class RaiseQueryViewModel
    {
        [Required(ErrorMessage = "Subject is required")]
        [StringLength(200)]
        public string Subject { get; set; } = string.Empty;

        [Required(ErrorMessage = "Message is required")]
        public string Message { get; set; } = string.Empty;
    }
}

