using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace MarinaHarborOps.Infrastructure.Data;

/// <summary>
/// Design-time factory for MarinaHarborOpsDbContext.
/// Used by EF Core CLI tools for migrations.
/// </summary>
public class MarinaHarborOpsDbContextFactory : IDesignTimeDbContextFactory<MarinaHarborOpsDbContext>
{
    public MarinaHarborOpsDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<MarinaHarborOpsDbContext>();
        optionsBuilder.UseSqlite("Data Source=marina_harbor_ops.db");

        return new MarinaHarborOpsDbContext(optionsBuilder.Options);
    }
}
