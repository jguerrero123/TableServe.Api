using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TableServe.Api.Data;
using TableServe.Api.Models;

namespace TableServe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MenuItemsController : ControllerBase
    {
        private readonly TableServeDbContext _db;

        public MenuItemsController(TableServeDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<MenuItem>>> GetAll()
        {
            return await _db.MenuItems.Include(menuItem => menuItem.Category).ToListAsync();
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<MenuItem>> GetById(int id)
        {
            var menuItem = await _db.MenuItems.Include(menuItem => menuItem.Category).SingleOrDefaultAsync((menuItem) => menuItem.Id == id);

            if (menuItem == null)
            {
                return NotFound();
            }

            return menuItem;
        }

        [HttpPost]
        public async Task<ActionResult<MenuItem>> Create(MenuItem menuItem)
        {
            _db.MenuItems.Add(menuItem);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = menuItem.Id }, menuItem);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, MenuItem menuItem)
        {
            if (id != menuItem.Id)
            {
                return BadRequest();
            }

            _db.Entry(menuItem).State = EntityState.Modified;
            await _db.SaveChangesAsync();

            return Ok(menuItem);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var menuItem = await _db.MenuItems.FindAsync(id);

            if (menuItem == null)
            {
                return NotFound();
            }

            _db.MenuItems.Remove(menuItem);
            await _db.SaveChangesAsync();

            return NoContent();
        }
    }
}
