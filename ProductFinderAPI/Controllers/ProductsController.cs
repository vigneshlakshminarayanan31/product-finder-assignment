using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductFinderAPI.Data;
using ProductFinderAPI.DTOs;

namespace ProductFinderAPI.Controllers
{
    [ApiController]
    [Route("api/products")]
    public class ProductsController : ControllerBase
    {
        private readonly AppDbContext _db;
        public ProductsController(AppDbContext db) { _db = db; }

        [HttpPost("filter")]
        public IActionResult FilterProducts(FilterRequest req)
        {
            var q = _db.Products.AsQueryable();

            if (!string.IsNullOrEmpty(req.Brand))
                q = q.Where(p => p.Brand == req.Brand);

            if (req.MinPrice.HasValue)
                q = q.Where(p => p.Price >= req.MinPrice);

            if (req.MaxPrice.HasValue)
                q = q.Where(p => p.Price <= req.MaxPrice);

            return Ok(q.ToList());
        }

        [HttpGet("{id}")]
        public IActionResult ProductDetails(int id)
        {
            var product = _db.Products.FirstOrDefault(p => p.ProductId == id);
            return Ok(product);
        }
    }
}
