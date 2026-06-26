using Microsoft.EntityFrameworkCore;
using System.Security.Principal;

namespace ASP_CORE_CRUDE_CodeFirst.Models
{
    public class EmployeeDBContext : DbContext
    {
        public EmployeeDBContext(DbContextOptions options) : base(options)
        {
            
        }
        public DbSet<Employee> Employees { get; set; }
    }
}
