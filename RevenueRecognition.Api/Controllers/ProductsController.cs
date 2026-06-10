using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RevenueRecognition.Api.Data;
using RevenueRecognition.Api.Domain;

namespace RevenueRecognition.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/products")]
public class ProductsController(AppDbContext db) : ControllerBase
{
    
    [HttpGet]
    public async Task<ActionResult<List<SoftwareProduct>>> Get()
    {
        var products = await db.SoftwareProducts
            .OrderBy(p => p.Id)
            .ToListAsync();

        return Ok(products);
    }
    
}