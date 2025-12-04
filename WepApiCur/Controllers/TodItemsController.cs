using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WepApiCur.Contex;
using WepApiCur.Models;

namespace WepApiCur.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TodItemsController : ControllerBase
    {
        private readonly AppDbContext _context;

        public TodItemsController(AppDbContext context)
        {
            _context = context;
        }

        // GET: api/TodItems
        [HttpGet]
        public async Task<ActionResult<IEnumerable<TodItem>>> GetTodItems()
        {
            return await _context.TodItems.ToListAsync();
        }

        // GET: api/TodItems/5
        [HttpGet("{id}")]
        public async Task<ActionResult<TodItem>> GetTodItem(long id)
        {
            var todItem = await _context.TodItems.FindAsync(id);

            if (todItem == null)
            {
                return NotFound();
            }

            return todItem;
        }

        // PUT: api/TodItems/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutTodItem(long id, TodItem todItem)
        {
            if (id != todItem.Id)
            {
                return BadRequest();
            }

            _context.Entry(todItem).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!TodItemExists(id))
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

        // POST: api/TodItems
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<TodItem>> PostTodItem(TodItem todItem)
        {
            _context.TodItems.Add(todItem);
            await _context.SaveChangesAsync();

            //return CreatedAtAction("GetTodItem", new { id = todItem.Id }, todItem);
            return CreatedAtAction(nameof(GetTodItem), new { id = todItem.Id }, todItem);
        }

        // DELETE: api/TodItems/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTodItem(long id)
        {
            var todItem = await _context.TodItems.FindAsync(id);
            if (todItem == null)
            {
                return NotFound();
            }

            _context.TodItems.Remove(todItem);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool TodItemExists(long id)
        {
            return _context.TodItems.Any(e => e.Id == id);
        }
    }
}
