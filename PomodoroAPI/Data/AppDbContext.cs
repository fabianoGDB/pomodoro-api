using Microsoft.EntityFrameworkCore;
using PomodoroAPI.Models;

namespace PomodoroAPI.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Cycle> Cycles { get; set; }
    }
}