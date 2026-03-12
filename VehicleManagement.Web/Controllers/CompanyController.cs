using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VehicleManagement.Application.Commands;
using VehicleManagement.Application.Queries;
using VehicleManagement.Application.Services;
using VehicleManagement.Web.Models;

namespace VehicleManagement.Web.Controllers;

[Authorize]
public class CompanyController : Controller
{
    private readonly CompanyService _companyService;
    private readonly IWebHostEnvironment _environment;
    private const string UploadFolder = "uploads/company";

    public CompanyController(CompanyService companyService, IWebHostEnvironment environment)
    {
        _companyService = companyService;
        _environment = environment;
    }

    [Authorize(Roles = "SuperAdmin,Admin,User")]
    public async Task<IActionResult> Index(int page = 1, int pageSize = 10, CancellationToken cancellationToken = default)
    {
        var query = new GetCompanyListQuery { Page = page, PageSize = pageSize };
        var result = await _companyService.GetCompanyListAsync(query, cancellationToken);
        return View(result);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public IActionResult Create()
    {
        return View(new CreateCompanyViewModel());
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateCompanyViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var companyLogoPath = await SaveFileAsync(model.CompanyLogoFile);
            var companySealPath = await SaveFileAsync(model.CompanySealFile);
            var signaturePath = await SaveFileAsync(model.AuthorizedSignatureImageFile);

            var command = new CreateCompanyCommand
            {
                CompanyName = model.CompanyName!,
                CompanyLogo = companyLogoPath,
                CompanySeal = companySealPath,
                CompanyPhoneNumber = model.CompanyPhoneNumber,
                CompanyEmailId = model.CompanyEmailId,
                SupportEmail = model.SupportEmail,
                CompanyAddress = model.CompanyAddress,
                Pincode = model.Pincode,
                Website = model.Website,
                GstNumber = model.GstNumber,
                PanNumber = model.PanNumber,
                BankName = model.BankName,
                BankAccountNumber = model.BankAccountNumber,
                IfscCode = model.IfscCode,
                BranchName = model.BranchName,
                AuthorizedSignatoryName = model.AuthorizedSignatoryName,
                AuthorizedSignatureImage = signaturePath
            };
            await _companyService.CreateCompanyAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpGet]
    public async Task<IActionResult> Edit(int id, CancellationToken cancellationToken = default)
    {
        var company = await _companyService.GetByIdAsync(id, cancellationToken);
        if (company == null)
            return NotFound();

        var model = new EditCompanyViewModel
        {
            CompanyId = company.CompanyId,
            CompanyName = company.CompanyName,
            ExistingCompanyLogo = company.CompanyLogo,
            ExistingCompanySeal = company.CompanySeal,
            CompanyPhoneNumber = company.CompanyPhoneNumber,
            CompanyEmailId = company.CompanyEmailId,
            SupportEmail = company.SupportEmail,
            CompanyAddress = company.CompanyAddress,
            Pincode = company.Pincode,
            Website = company.Website,
            GstNumber = company.GstNumber,
            PanNumber = company.PanNumber,
            BankName = company.BankName,
            BankAccountNumber = company.BankAccountNumber,
            IfscCode = company.IfscCode,
            BranchName = company.BranchName,
            AuthorizedSignatoryName = company.AuthorizedSignatoryName,
            ExistingAuthorizedSignatureImage = company.AuthorizedSignatureImage
        };
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(EditCompanyViewModel model, CancellationToken cancellationToken = default)
    {
        if (ModelState.IsValid)
        {
            var companyLogoPath = await SaveFileAsync(model.CompanyLogoFile) ?? model.ExistingCompanyLogo;
            var companySealPath = await SaveFileAsync(model.CompanySealFile) ?? model.ExistingCompanySeal;
            var signaturePath = await SaveFileAsync(model.AuthorizedSignatureImageFile) ?? model.ExistingAuthorizedSignatureImage;

            var command = new UpdateCompanyCommand
            {
                CompanyId = model.CompanyId,
                CompanyName = model.CompanyName!,
                CompanyLogo = companyLogoPath,
                CompanySeal = companySealPath,
                CompanyPhoneNumber = model.CompanyPhoneNumber,
                CompanyEmailId = model.CompanyEmailId,
                SupportEmail = model.SupportEmail,
                CompanyAddress = model.CompanyAddress,
                Pincode = model.Pincode,
                Website = model.Website,
                GstNumber = model.GstNumber,
                PanNumber = model.PanNumber,
                BankName = model.BankName,
                BankAccountNumber = model.BankAccountNumber,
                IfscCode = model.IfscCode,
                BranchName = model.BranchName,
                AuthorizedSignatoryName = model.AuthorizedSignatoryName,
                AuthorizedSignatureImage = signaturePath
            };
            await _companyService.UpdateCompanyAsync(command, cancellationToken);
            return RedirectToAction(nameof(Index));
        }
        return View(model);
    }

    [Authorize(Roles = "SuperAdmin,Admin")]
    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id, CancellationToken cancellationToken = default)
    {
        await _companyService.DeleteCompanyAsync(id, cancellationToken);
        return RedirectToAction(nameof(Index));
    }

    private async Task<string?> SaveFileAsync(IFormFile? file)
    {
        if (file == null || file.Length == 0)
            return null;

        var uploadPath = Path.Combine(_environment.WebRootPath, UploadFolder);
        Directory.CreateDirectory(uploadPath);

        var extension = Path.GetExtension(file.FileName);
        var fileName = $"{Guid.NewGuid()}{extension}";
        var filePath = Path.Combine(uploadPath, fileName);

        await using (var stream = new FileStream(filePath, FileMode.Create))
        {
            await file.CopyToAsync(stream);
        }

        return $"{UploadFolder}/{fileName}";
    }
}
