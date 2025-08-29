using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using ZeypersoApi.Data;
using ZeypersoApi.Models;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace ZeypersoApi.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PersonellerController : ControllerBase
    {
        private readonly ApplicationDbContext _context;
        public PersonellerController(ApplicationDbContext context) => _context = context;

        
        [HttpGet]
        public async Task<ActionResult<List<Personel>>> GetAll()
            => await _context.Personeller.AsNoTracking().ToListAsync();

        
        [HttpGet("{id:int}")]
        public async Task<ActionResult<Personel>> Get(int id)
        {
            var p = await _context.Personeller.FindAsync(id);
            return p is null ? NotFound() : p;
        }

      
        [HttpPost]
        public async Task<ActionResult<Personel>> Create(Personel p)
        {
            await _context.Personeller.AddAsync(p);      
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(Get), new { id = p.Id }, p);
        }

        
        [HttpPut("{id:int}")]
        public async Task<IActionResult> Update(int id, Personel p)
        {
            if (id != p.Id) return BadRequest();

            
            _context.Entry(p).State = EntityState.Modified;   
            await _context.SaveChangesAsync();
            return NoContent();

            
        }

        
        [HttpDelete("{id:int}")]
        public async Task<IActionResult> Delete(int id)
        {
            var p = await _context.Personeller.FindAsync(id);
            if (p is null) return NotFound();

            _context.Personeller.Remove(p);               
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}

