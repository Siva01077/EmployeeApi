using EMPLOYEEAPIPROJECT.Model;
using Microsoft.EntityFrameworkCore;
namespace EMPLOYEEAPIPROJECT.EmDbcontext
{
    public class EmployeeDbContext:DbContext
    {
        public EmployeeDbContext(DbContextOptions<EmployeeDbContext> options): base(options)
        {

        }
        public DbSet<Employeemodel> Employees { get; set; }
    }
}
