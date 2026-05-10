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
    public class PetRatingsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public PetRatingsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/PetRatings
        [HttpGet]
        public async Task<ActionResult<IEnumerable<PetRating>>> GetPetRatings()
        {
            return await _context.PetRatings.ToListAsync();
        }

        // GET: api/PetRatings/5
        [HttpGet("{id}")]
        public async Task<ActionResult<PetRating>> GetPetRating(int id)
        {
            var petRating = await _context.PetRatings.FindAsync(id);

            if (petRating == null)
            {
                return NotFound();
            }

            return petRating;
        }

        // PUT: api/PetRatings/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutPetRating(int id, PetRating petRating)
        {
            if (id != petRating.RatingId)
            {
                return BadRequest();
            }

            _context.Entry(petRating).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!PetRatingExists(id))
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

        // POST: api/PetRatings
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<PetRating>> PostPetRating(PetRating petRating)
        {
            _context.PetRatings.Add(petRating);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetPetRating", new { id = petRating.RatingId }, petRating);
        }

        // DELETE: api/PetRatings/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeletePetRating(int id)
        {
            var petRating = await _context.PetRatings.FindAsync(id);
            if (petRating == null)
            {
                return NotFound();
            }

            _context.PetRatings.Remove(petRating);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool PetRatingExists(int id)
        {
            return _context.PetRatings.Any(e => e.RatingId == id);
        }
    }
}
