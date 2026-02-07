using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ProductFinderAPI.Data;
using ProductFinderAPI.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace ProductFinderAPI.Controllers
{
    [ApiController]
    [Route("api/filters")]
    public class FiltersController : ControllerBase
    {
        private readonly AppDbContext _db;
        public FiltersController(AppDbContext db) { _db = db; }

        [HttpGet]
        public IActionResult GetFilters()
        {
            var brands = _db.Products.Select(x => x.Brand).Distinct().ToList();

            var attributes = _db.Filters
         .FromSqlRaw("SELECT AttributeName, AttributeValue FROM Attributes A JOIN ProductAttributes PA ON A.AttributeId=PA.AttributeId")
                .ToList();

            return Ok(new { brands });
        }
    }
}
