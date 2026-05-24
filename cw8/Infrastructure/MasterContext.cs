using Microsoft.EntityFrameworkCore;

namespace cw8.Infrastructure;

public class MasterContext : DbContext
{
    public MasterContext()
    {
    }
    
    public MasterContext(DbContextOptions<MasterContext> options)
        : base(options)
    {
    }
    
    public virtual DbSet<>
}