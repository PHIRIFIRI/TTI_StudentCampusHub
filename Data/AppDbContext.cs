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

        public DbSet<AuditLog> AuditLogs { get; set; }  // By adding this class line
        //This will create a new table in the SQLite database to store audit logs,
        //allowing us to keep track of important admin actions with details on who performed the action,
        //what the action was, and when it occurred.
    }
}