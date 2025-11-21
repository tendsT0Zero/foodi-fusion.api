using Microsoft.EntityFrameworkCore;

namespace foodi_fusion.api.Data
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }
    }
}
