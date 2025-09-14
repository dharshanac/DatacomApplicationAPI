using DatacomApplicationAPI.Entities;
using Microsoft.EntityFrameworkCore;

namespace DatacomApplicationAPI.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options) { }

        public DbSet<JobApplication> JobApplications { get; set; }
    }
}
