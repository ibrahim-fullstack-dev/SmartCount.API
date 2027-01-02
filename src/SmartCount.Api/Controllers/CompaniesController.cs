using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using SmartCount.Api.Authorization;
using SmartCount.Application.Features.Companies.DTOs;
using SmartCount.Application.Features.Companies.Interfaces;
using SmartCount.Domain.Constants;

namespace SmartCount.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CompaniesController : ControllerBase
{
    private readonly ICompanyService _companyService;

    public CompaniesController(ICompanyService companyService)
    {
        _companyService = companyService;
    }

    [HttpPost]
    [HasPermission(Permissions.Organization.Companies.Create)]
    public async Task<IActionResult> Create(CreateCompanyDto request,CancellationToken cancellationToken)
    {
        await _companyService.CreateAsync(request, cancellationToken);

        return Created(); // CreatedAtAction
    }

    [HttpGet("{id:int}")]
    [HasPermission(Permissions.Organization.Companies.View)]
    public async Task<ActionResult<CompanyDto>> GetById(int id,CancellationToken cancellationToken)
    {
        CompanyDto? company = await _companyService.GetByIdAsync(id, cancellationToken);

        if (company is null)
            return NotFound();

        return Ok(company);
    }

    [HttpGet]
    [HasPermission(Permissions.Organization.Companies.View)]
    public async Task<ActionResult<IReadOnlyCollection<CompanyDto>>> GetAll(CancellationToken cancellationToken)
    {
        var companies = await _companyService.GetAllAsync(cancellationToken);

        return Ok(companies);
    }

    [HttpPut("{id:int}")]
    [HasPermission(Permissions.Organization.Companies.Update)]
    public async Task<IActionResult> Update(int id,UpdateCompanyDto request,CancellationToken cancellationToken)
    {
        await _companyService.UpdateAsync(id, request, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/default-currency/{currencyId:int}")]
    [HasPermission(Permissions.Organization.Companies.ChangeDefaultCurrency)]
    public async Task<IActionResult> ChangeDefaultCurrency(int id,int currencyId,CancellationToken cancellationToken)
    {
        await _companyService.ChangeDefaultCurrencyAsync(id, currencyId, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/activate")]
    [HasPermission(Permissions.Organization.Companies.Activate)]
    public async Task<IActionResult> Activate(int id,CancellationToken cancellationToken)
    {
        await _companyService.ActivateAsync(id, cancellationToken);

        return NoContent();
    }

    [HttpPatch("{id:int}/deactivate")]
    [HasPermission(Permissions.Organization.Companies.Deactivate)]
    public async Task<IActionResult> Deactivate(int id,CancellationToken cancellationToken)
    {
        await _companyService.DeactivateAsync(id, cancellationToken);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    [HasPermission(Permissions.Organization.Companies.Delete)]
    public async Task<IActionResult> Delete(int id,CancellationToken cancellationToken)
    {
        await _companyService.DeleteAsync(id, cancellationToken);

        return NoContent();
    }
}