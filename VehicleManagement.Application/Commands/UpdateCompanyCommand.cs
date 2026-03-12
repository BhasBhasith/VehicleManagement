namespace VehicleManagement.Application.Commands;

public class UpdateCompanyCommand
{
    public int CompanyId { get; set; }
    public string CompanyName { get; set; } = string.Empty;
    public string? CompanyLogo { get; set; }
    public string? CompanySeal { get; set; }
    public string? CompanyPhoneNumber { get; set; }
    public string? CompanyEmailId { get; set; }
    public string? SupportEmail { get; set; }
    public string? CompanyAddress { get; set; }
    public string? Pincode { get; set; }
    public string? Website { get; set; }
    public string? GstNumber { get; set; }
    public string? PanNumber { get; set; }
    public string? BankName { get; set; }
    public string? BankAccountNumber { get; set; }
    public string? IfscCode { get; set; }
    public string? BranchName { get; set; }
    public string? AuthorizedSignatoryName { get; set; }
    public string? AuthorizedSignatureImage { get; set; }
}
