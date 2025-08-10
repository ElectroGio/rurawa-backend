using Application.Common.Models;
using Application.Companies.Commands.CreateCompany;
using Application.Companies.Commands.DeleteCompany;
using Application.Companies.Commands.UpdateCompany;
using Application.Companies.DTOs;
using Application.Companies.Queries.GetCompanies;
using Application.Companies.Queries.GetCompanyById;
using Mapster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Presentation.Controllers;

/// <summary>
/// Represents the company controller.
/// </summary>
public sealed class CompaniesController : ApiController
{
    
    /// <summary>
    /// Retrieves a list of companies.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A list of companies.</returns>
    [Authorize]
    [HttpGet]
    [ProducesResponseType(typeof(PaginatedResponse<CompanyResponse>), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCompaniesAsync(
        CancellationToken cancellationToken,
        [FromQuery] int pageSize = 10,
        [FromQuery] int pageNumber = 1
    )
    {
        // 1. Creates the query with the parameters.
        var query = new GetCompaniesQuery(pageSize, pageNumber);
        // 2. Sends the Query to the corresponding handler through MediatR.
        var permission = await Sender.Send(query, cancellationToken);
        // 3. Return 200 response with the retrieved data.
        return Ok(permission);
    }
    
    
    /// <summary>
    /// Gets the company with the specified identifier, if it exists.
    /// </summary>
    /// <param name="id">The company identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The company with the specified identifier, if it exists.</returns>
    [Authorize]
    [HttpGet("{id}")]
    [ProducesResponseType(typeof(CompanyResponse), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> GetCompanyAsync(Guid id, CancellationToken cancellationToken)
    {
        var query = new GetCompanyByIdQuery(id);
        var permissionType = await Sender.Send(query, cancellationToken);
        return Ok(permissionType);
    }
    
    

    /// <summary>
    /// Creates a new company based on the specified request.
    /// </summary>
    /// <param name="request">The create company request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the newly created company.</returns>
    [Authorize]
    [HttpPost]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(CreateCompanyAsync))]
    public async Task<IActionResult> CreateCompanyAsync(
        [FromBody] CreateCompanyRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<CreateCompanyCommand>();
        var permissionTypeId = await Sender.Send(command, cancellationToken);
        return CreatedAtAction(nameof(CreateCompanyAsync), new { permissionTypeId }, permissionTypeId);
    }
    
    /// <summary>
    /// Updates a company based on the specified request.
    /// </summary>
    /// <param name="id">The company identifier.</param>
    /// <param name="request">The update company request.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the updated company.</returns>
    [Authorize]
    [HttpPatch("{id}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(UpdateCompanyAsync))]
    public async Task<IActionResult> UpdateCompanyAsync(
        Guid id,
        [FromBody] UpdateCompanyRequest request,
        CancellationToken cancellationToken
    )
    {
        var command = request.Adapt<UpdateCompanyCommand>() with { Id = id };
        var permissionId = await Sender.Send(command, cancellationToken);
        return Ok(permissionId);
    }
    
    /// <summary>
    /// Delete a company based on the specified request.
    /// </summary>
    /// <param name="id">The company identifier.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The identifier of the deleted company.</returns>
    [Authorize]
    [HttpDelete("{id}")]
    [ProducesResponseType(typeof(Guid), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ActionName(nameof(DeleteCompanyAsync))]
    public async Task<IActionResult> DeleteCompanyAsync(
        Guid id,
        CancellationToken cancellationToken
    )
    {
        // 1. Creates the query with the parameters to search by id.
        var command = new DeleteCompanyCommand(id);
        
        var permissionId = await Sender.Send(command, cancellationToken);
        return Ok(permissionId);
    }
}