using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Api.Domain;
using RevenueRecognition.Api.Models;
using RevenueRecognition.Api.Services;

namespace RevenueRecognition.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/customers")]
public class CustomersController(CustomerService customers) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Customer>>> Get()
    {
        return Ok(await customers.GetAsync());
    }
    

    [HttpPost]
    public async Task<ActionResult<Customer>> Add(CreateCustomerRequest request)
    {
        var customer = await customers.AddAsync(request);
        return Created(string.Empty, customer);
    }
    

    [HttpPut("{id:int}/individual")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Customer>> UpdateIndividual(int id, UpdateIndividualCustomerRequest request)
    {
        return Ok(await customers.UpdateIndividualAsync(id, request));
    }
    

    [HttpPut("{id:int}/company")]
    [Authorize(Roles = "Admin")]
    public async Task<ActionResult<Customer>> UpdateCompany(int id, UpdateCompanyCustomerRequest request)
    {
        return Ok(await customers.UpdateCompanyAsync(id, request));
    }
    

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin")]
    public async Task<IActionResult> Delete(int id)
    {
        await customers.DeleteAsync(id);
        return NoContent();
    }
    
}
