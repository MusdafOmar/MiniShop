using Microsoft.AspNetCore.Mvc;
using MiniShop.Api.Models;

namespace MiniShop.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    [HttpGet]
    public ActionResult<List<Product>> GetAll()
    {
        var products = new List<Product>
        {
            new Product { Id = 1, Name = "T-Shirt", Price = 199 },
            new Product { Id = 2, Name = "Mug", Price = 129 }
        };

        return Ok(products);
    }
}
