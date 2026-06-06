using Bilet15Exam.Models;
using Microsoft.EntityFrameworkCore;

namespace Bilet15Exam.DAL
{
    public class AppDbContext:DbContext
    {

        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Slide> Slides { get; set; }

    }
}
