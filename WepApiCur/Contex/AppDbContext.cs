using Microsoft.EntityFrameworkCore;
using WepApiCur.Models;

namespace WepApiCur.Contex
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {

        }

        public DbSet<TodItem> TodItems { get; set; }

    }
}
