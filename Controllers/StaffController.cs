using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TableServe.Api.Data;
using TableServe.Api.Models;

namespace TableServe.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StaffController : ControllerBase
    {
        private TableServeDbContext _db;

        public StaffController(TableServeDbContext db)
        {
            _db = db;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Staff>>> GetAll()
        {
            return await _db.Staff.ToListAsync();
        }

        // GET: api/staff/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Staff>> GetById(int id)
        {
            var staff = await _db.Staff.FindAsync(id);
            if (staff == null) return NotFound();
            return staff;
        }

        // POST: api/Staff
        [HttpPost]
        public async Task<ActionResult<Staff>> Create(Staff newStaff)
        {
            newStaff.Password = BCrypt.Net.BCrypt.HashPassword(newStaff.Password);
            _db.Staff.Add(newStaff);
            await _db.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newStaff.Id }, newStaff);
        }
       


        // DELETE: api/Staff/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var staff = await _db.Staff.FindAsync(id);
            if (staff == null)
            {
                return NotFound();
            }

            _db.Staff.Remove(staff);
            await _db.SaveChangesAsync();

            return NoContent();
        }

    }

}
