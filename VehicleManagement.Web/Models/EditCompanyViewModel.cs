using System.ComponentModel.DataAnnotations;

namespace VehicleManagement.Web.Models;

public class EditCompanyViewModel
{
    public int CompanyId { get; set; }

    [Required(ErrorMessage = "Company name is required")]
    [StringLength(200)]
    [Display(Name = "Company Name")]
    public string? CompanyName { get; set; }

    [Display(Name = "Company Logo")]
    public IFormFile? CompanyLogoFile { get; set; }

    public string? ExistingCompanyLogo { get; set; }

    [Display(Name = "Company Seal")]
    public IFormFile? CompanySealFile { get; set; }

    public string? ExistingCompanySeal { get; set; }

    [StringLength(20)]
    [RegularExpression(@"^[\d\s\-\+\(\)]+$", ErrorMessage = "Invalid phone number format")]
    [Display(Name = "Company Phone Number")]
    public string? CompanyPhoneNumber { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email address")]
    [StringLength(200)]
    [Display(Name = "Company Email")]
    public string? CompanyEmailId { get; set; }

    [EmailAddress(ErrorMessage = "Invalid email address")]
    [StringLength(200)]
    [Display(Name = "Support Email")]
    public string? SupportEmail { get; set; }

    [StringLength(500)]
    [Display(Name = "Company Address")]
    public string? CompanyAddress { get; set; }

    [StringLength(20)]
    [Display(Name = "Pincode")]
    public string? Pincode { get; set; }

    [StringLength(200)]
    [Display(Name = "Website")]
    public string? Website { get; set; }

    [StringLength(50)]
    [RegularExpression(@"^$|^[0-9]{2}[A-Z]{5}[0-9]{4}[A-Z]{1}[1-9A-Z]{1}Z[0-9A-Z]{1}$", ErrorMessage = "Invalid GST number format")]
    [Display(Name = "GST Number")]
    public string? GstNumber { get; set; }

    [StringLength(20)]
    [RegularExpression(@"^$|^[A-Z]{5}[0-9]{4}[A-Z]{1}$", ErrorMessage = "Invalid PAN number format (e.g. ABCDE1234F)")]
    [Display(Name = "PAN Number")]
    public string? PanNumber { get; set; }

    [StringLength(200)]
    [Display(Name = "Bank Name")]
    public string? BankName { get; set; }

    [StringLength(50)]
    [Display(Name = "Bank Account Number")]
    public string? BankAccountNumber { get; set; }

    [StringLength(20)]
    [Display(Name = "IFSC Code")]
    public string? IfscCode { get; set; }

    [StringLength(200)]
    [Display(Name = "Branch Name")]
    public string? BranchName { get; set; }

    [StringLength(200)]
    [Display(Name = "Authorized Signatory Name")]
    public string? AuthorizedSignatoryName { get; set; }

    [Display(Name = "Authorized Signature Image")]
    public IFormFile? AuthorizedSignatureImageFile { get; set; }

    public string? ExistingAuthorizedSignatureImage { get; set; }
}
