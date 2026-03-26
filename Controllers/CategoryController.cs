using AspNetCore_CRUD_CategoryProduct.Dal;
using AspNetCore_CRUD_CategoryProduct.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Threading.Tasks;

namespace AspNetCore_CRUD_CategoryProduct.Controllers
{
    [Route("api/[controller]/[action]")]
    [ApiController]
    public class CategoryController : ControllerBase
    {
        private readonly CategoryProductDbContext _db;
        public CategoryController(CategoryProductDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<IActionResult> GetCategories()
        {
            var categories = await _db.Categories.Include(p => p.Products).ToListAsync();
            return Ok(categories);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var categories = await _db.Categories.Include(p => p.Products).FirstOrDefaultAsync(c => c.Id == id);
            return Ok(categories);
        }

        [HttpGet("Products")]
        public async Task<IActionResult> ProductsAssociatedWithCategory(int id)
        {
            var category = await _db.Categories.FindAsync(id);

            var products = await _db.Products.Where(p => p.CategoryId == id).Include(i=>i.CategoryNav).Select(a =>
            new
            {
                a.Name,
                a.Price,
                a.Stock,
                Category = new
                {
                    a.CategoryNav.Name,
                    a.CategoryNav.Description
                }
            }).ToListAsync();

            return Ok(products);
        }

        [HttpPost]
        public async Task<IActionResult> Create(Category category)
        {

            var category_name = await _db.Categories.AnyAsync(c => c.Name == category.Name);
            if (category == null)
            {
                return BadRequest("The datas can not be null");
            }
            if (category_name)
            {
                return BadRequest("Category name already exists.");
            }
            _db.Categories.Add(category);
            await _db.SaveChangesAsync();
            return CreatedAtAction(nameof(GetById), new { id = category.Id }, category);
        }


        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, Category category)
        {
            var existingCategory = await _db.Categories.FindAsync(id);
            if (existingCategory == null)
            {
                return NotFound();
            }

            _db.Entry(existingCategory).CurrentValues.SetValues(category);
            await _db.SaveChangesAsync();
            return Ok("Categry name was changed successfully");
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _db.Categories.FindAsync(id);

            var products = await _db.Products.AnyAsync(p => p.CategoryId == id);

            if (category == null)
            {
                return NotFound();
            }

            if (products)
            {
                return BadRequest("Cannot delete category with associated products.");
            }

            _db.Categories.Remove(category);
            await _db.SaveChangesAsync();
            return Ok("Category was deleted successfully");
        }
    }
}
