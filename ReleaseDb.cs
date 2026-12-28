using Microsoft.EntityFrameworkCore;
class ReleaseDb : DbContext
{
    public ReleaseDb(DbContextOptions<ReleaseDb> options)
        : base(options) { }

    public DbSet<Release> Releases => Set<Release>();
}