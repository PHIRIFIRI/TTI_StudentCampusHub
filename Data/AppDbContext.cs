namespace TTI_StudentCampusHub.Data
{
    using Microsoft.EntityFrameworkCore;
    using TTI_StudentCampusHub.Models;



    /// This class represents the database context for our application, 
    /// using Entity Framework Core to interact with a SQLite database.
    /// 
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        // Each DbSet = one table in SQLite
        public DbSet<BursaryApplication> BursaryApplications { get; set; }
        public DbSet<StudentProgress> StudentProgresses { get; set; }
    }
}