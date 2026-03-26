using AspNetCore_CRUD_CategoryProduct.Dal;
using AspNetCore_CRUD_CategoryProduct.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetCore_CRUD_CategoryProduct.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly CategoryProductDbContext _db;

        public ProductController(CategoryProductDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetProducts()
        {
            //var products = await _db.Products.ToListAsync();
            var products = await _db.Products.Select(a =>
            new
            {
                a.Id,
                a.Name,
                a.Price,
                a.Stock,
                a.CategoryId,
                CategoryName = a.CategoryNav.Name
            }).ToListAsync();
            return Ok(products);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var product = await _db.Products.FirstOrDefaultAsync(w => w.Id == id);
            product.CategoryNav = await _db.Categories.FirstOrDefaultAsync(w => w.Id == product.CategoryId);
            var result = _db.Products.Where(w => w.Id == product.Id).Select(a => 
            new
            {
                a.Id,
                a.Name,
                a.Price,
                a.Stock,
                CategoryName = product.CategoryNav.Name
            }).FirstOrDefault();

            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Product product)
        {
            var category = await _db.Categories.FindAsync(product.CategoryId);
            if (category == null)
            {
                return BadRequest("Category not found.");
            }
            _db.Products.Add(product);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = product.Id }, product);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Product product)
        {
            if (id != product.Id)
            {
                return BadRequest("ID mismatch.");
            }
            var existingProduct = await _db.Products.FindAsync(id);
            if (existingProduct == null)
            {
                return NotFound("Product not found.");
            }

            existingProduct.CategoryId = product.CategoryId;
            _db.Entry(existingProduct).CurrentValues.SetValues(existingProduct);
            await _db.SaveChangesAsync();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var product = await _db.Products.FindAsync(id);
            if (product == null)
            {
                return NotFound("Product not found.");
            }
            _db.Products.Remove(product);
            await _db.SaveChangesAsync();
            return NoContent();
        }
    }
}
