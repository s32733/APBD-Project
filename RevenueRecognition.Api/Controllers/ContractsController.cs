using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using RevenueRecognition.Api.Domain;
using RevenueRecognition.Api.Models;
using RevenueRecognition.Api.Services;

namespace RevenueRecognition.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/contracts")]
public class ContractsController(ContractService contracts) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<Contract>>> Get()
    {
        return Ok(await contracts.GetAsync());
    }

    
    [HttpPost]
    public async Task<ActionResult<Contract>> Create(CreateContractRequest request)
    {
        var contract = await contracts.CreateAsync(request);
        return Created(string.Empty, contract);
    }
    

    [HttpPost("{id:int}/payments")]
    public async Task<ActionResult<Contract>> Pay(int id, ContractPaymentRequest request)
    {
        return Ok(await contracts.AcceptPaymentAsync(id, request));
    }
    

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        await contracts.DeleteAsync(id);
        return NoContent();
    }
}
