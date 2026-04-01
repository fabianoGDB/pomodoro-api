using System.Runtime.CompilerServices;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using PomodoroAPI.Data;
using PomodoroAPI.Models;

namespace PomodoroAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class CyclesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public CyclesController(AppDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<Cycle>>> GetCycles()
        {
            Console.WriteLine("request recebida");
            return await _context.Cycles.ToListAsync();
        }

        [HttpPost]
        public async Task<ActionResult<Cycle>> AddCycle(Cycle cycle)
        {
            _context.Cycles.Add(cycle);
            await _context.SaveChangesAsync();
            return CreatedAtAction(nameof(GetCycles), new { id = cycle.Id }, cycle);
        }
    }
}