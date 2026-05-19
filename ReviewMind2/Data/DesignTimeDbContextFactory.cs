using System.IO;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace ReviewMind2.Data;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<ReviewDbContext>
{
    public ReviewDbContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<ReviewDbContext>();
        var dbPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "reviews.db");
        optionsBuilder.UseSqlite($"Data Source={dbPath}");
        return new ReviewDbContext(optionsBuilder.Options);
    }
}