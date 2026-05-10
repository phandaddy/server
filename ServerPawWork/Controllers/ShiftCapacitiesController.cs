using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ServerPawWork.Data;
using ServerPawWork.Models;

namespace ServerPawWork.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ShiftCapacitiesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public ShiftCapacitiesController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/ShiftCapacities
        [HttpGet]
        public async Task<ActionResult<IEnumerable<ShiftCapacity>>> GetShiftCapacities()
        {
            return await _context.ShiftCapacities.ToListAsync();
        }

        // GET: api/ShiftCapacities/5
        [HttpGet("{id}")]
        public async Task<ActionResult<ShiftCapacity>> GetShiftCapacity(int id)
        {
            var shiftCapacity = await _context.ShiftCapacities.FindAsync(id);

            if (shiftCapacity == null)
            {
                return NotFound();
            }

            return shiftCapacity;
        }

        // PUT: api/ShiftCapacities/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutShiftCapacity(int id, ShiftCapacity shiftCapacity)
        {
            if (id != shiftCapacity.CapacityId)
            {
                return BadRequest();
            }

            _context.Entry(shiftCapacity).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!ShiftCapacityExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/ShiftCapacities
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<ShiftCapacity>> PostShiftCapacity(ShiftCapacity shiftCapacity)
        {
            _context.ShiftCapacities.Add(shiftCapacity);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetShiftCapacity", new { id = shiftCapacity.CapacityId }, shiftCapacity);
        }

        // DELETE: api/ShiftCapacities/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteShiftCapacity(int id)
        {
            var shiftCapacity = await _context.ShiftCapacities.FindAsync(id);
            if (shiftCapacity == null)
            {
                return NotFound();
            }

            _context.ShiftCapacities.Remove(shiftCapacity);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool ShiftCapacityExists(int id)
        {
            return _context.ShiftCapacities.Any(e => e.CapacityId == id);
        }
    }
}
