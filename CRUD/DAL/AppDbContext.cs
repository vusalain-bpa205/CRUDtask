using CRUD.Models;
using Microsoft.EntityFrameworkCore;

namespace CRUD.DAL
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> option) : base(option) { }
        public DbSet<Slider> Sliders { get; set; }

    }
}
