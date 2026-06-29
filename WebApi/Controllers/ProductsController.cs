// WebApi/Controllers/ProductsController.cs
using Microsoft.AspNetCore.Mvc;
using EnterpriseApp.Application.Products.Commands;

namespace EnterpriseApp.WebApi.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateProductCommand command, [FromServices] CreateProductCommandHandler handler)
    {
        var productId = await handler.Handle(command, default);
        return CreatedAtAction(nameof(Create), new { id = productId }, command);
    }
}
