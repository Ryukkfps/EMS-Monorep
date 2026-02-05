using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EMS.Data;
using EMS.Models;

namespace EMS.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OtherAllowancesController : ControllerBase
    {
        private readonly EMSDbContext _context;

        public OtherAllowancesController(EMSDbContext context)
        {
            _context = context;
        }

        // GET: api/OtherAllowances
        [HttpGet]
        public async Task<ActionResult<IEnumerable<OtherAllowance>>> GetOtherAllowances()
        {
            return await _context.OtherAllowances.ToListAsync();
        }

        // GET: api/OtherAllowances/5
        [HttpGet("{id}")]
        public async Task<ActionResult<OtherAllowance>> GetOtherAllowance(int id)
        {
            var otherAllowance = await _context.OtherAllowances.FindAsync(id);

            if (otherAllowance == null)
            {
                return NotFound();
            }

            return otherAllowance;
        }

        // PUT: api/OtherAllowances/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutOtherAllowance(int id, OtherAllowance otherAllowance)
        {
            if (id != otherAllowance.OAID)
            {
                return BadRequest();
            }

            _context.Entry(otherAllowance).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!OtherAllowanceExists(id))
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

        // POST: api/OtherAllowances
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<OtherAllowance>> PostOtherAllowance(OtherAllowance otherAllowance)
        {
            _context.OtherAllowances.Add(otherAllowance);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetOtherAllowance", new { id = otherAllowance.OAID }, otherAllowance);
        }

        // DELETE: api/OtherAllowances/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteOtherAllowance(int id)
        {
            var otherAllowance = await _context.OtherAllowances.FindAsync(id);
            if (otherAllowance == null)
            {
                return NotFound();
            }

            _context.OtherAllowances.Remove(otherAllowance);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool OtherAllowanceExists(int id)
        {
            return _context.OtherAllowances.Any(e => e.OAID == id);
        }
    }
}
