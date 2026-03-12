using VehicleManagement.Application.Commands;
using VehicleManagement.Application.DTOs;
using VehicleManagement.Application.Interfaces;
using VehicleManagement.Application.Queries;
using VehicleManagement.Domain.Entities;

namespace VehicleManagement.Application.Services;

public class CompanyService
{
    private readonly ICompanyRepository _companyRepository;

    public CompanyService(ICompanyRepository companyRepository)
    {
        _companyRepository = companyRepository;
    }

    public async Task<GetCompanyListResult> GetCompanyListAsync(GetCompanyListQuery query, CancellationToken cancellationToken = default)
    {
        var companies = await _companyRepository.GetAllAsync(query.Page, query.PageSize, cancellationToken);
        var totalCount = await _companyRepository.GetCountAsync(cancellationToken);

        var dtos = companies.Select(c => MapToDto(c));

        return new GetCompanyListResult
        {
            Companies = dtos,
            TotalCount = totalCount,
            Page = query.Page,
            PageSize = query.PageSize
        };
    }

    public async Task<CompanyDto?> GetByIdAsync(int id, CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(id, cancellationToken);
        return company == null ? null : MapToDto(company);
    }

    public async Task<int> CreateCompanyAsync(CreateCompanyCommand command, CancellationToken cancellationToken = default)
    {
        var company = new Company
        {
            CompanyName = command.CompanyName,
            CompanyLogo = command.CompanyLogo,
            CompanySeal = command.CompanySeal,
            CompanyPhoneNumber = command.CompanyPhoneNumber,
            CompanyEmailId = command.CompanyEmailId,
            SupportEmail = command.SupportEmail,
            CompanyAddress = command.CompanyAddress,
            Pincode = command.Pincode,
            Website = command.Website,
            GstNumber = command.GstNumber,
            PanNumber = command.PanNumber,
            BankName = command.BankName,
            BankAccountNumber = command.BankAccountNumber,
            IfscCode = command.IfscCode,
            BranchName = command.BranchName,
            AuthorizedSignatoryName = command.AuthorizedSignatoryName,
            AuthorizedSignatureImage = command.AuthorizedSignatureImage
        };

        var created = await _companyRepository.AddAsync(company, cancellationToken);
        return created.CompanyId;
    }

    public async Task UpdateCompanyAsync(UpdateCompanyCommand command, CancellationToken cancellationToken = default)
    {
        var company = await _companyRepository.GetByIdAsync(command.CompanyId, cancellationToken)
            ?? throw new InvalidOperationException($"Company with ID {command.CompanyId} not found.");

        company.CompanyName = command.CompanyName;
        company.CompanyLogo = command.CompanyLogo;
        company.CompanySeal = command.CompanySeal;
        company.CompanyPhoneNumber = command.CompanyPhoneNumber;
        company.CompanyEmailId = command.CompanyEmailId;
        company.SupportEmail = command.SupportEmail;
        company.CompanyAddress = command.CompanyAddress;
        company.Pincode = command.Pincode;
        company.Website = command.Website;
        company.GstNumber = command.GstNumber;
        company.PanNumber = command.PanNumber;
        company.BankName = command.BankName;
        company.BankAccountNumber = command.BankAccountNumber;
        company.IfscCode = command.IfscCode;
        company.BranchName = command.BranchName;
        company.AuthorizedSignatoryName = command.AuthorizedSignatoryName;
        company.AuthorizedSignatureImage = command.AuthorizedSignatureImage;

        await _companyRepository.UpdateAsync(company, cancellationToken);
    }

    public async Task DeleteCompanyAsync(int id, CancellationToken cancellationToken = default)
    {
        await _companyRepository.DeleteAsync(id, cancellationToken);
    }

    private static CompanyDto MapToDto(Company company)
    {
        return new CompanyDto
        {
            CompanyId = company.CompanyId,
            CompanyName = company.CompanyName,
            CompanyLogo = company.CompanyLogo,
            CompanySeal = company.CompanySeal,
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
            AuthorizedSignatureImage = company.AuthorizedSignatureImage
        };
    }
}
