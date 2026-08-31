using EMPLOYEEAPIPROJECT.Controllers;
using EMPLOYEEAPIPROJECT.EmDbcontext;
using EMPLOYEEAPIPROJECT.Model;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAPI.tests
{
   public class EmployeeControllerTests
    {
        private EmployeeDbContext GetDbContext()
        {
               var options = new DbContextOptionsBuilder<EmployeeDbContext>()
                .UseInMemoryDatabase(Guid.NewGuid().ToString())
                .Options;

            return new EmployeeDbContext(options);
        }

        [Fact]
        public async Task GetEmployees_ReturnsAllEmployees()
        {
            // Arrange

            var context = GetDbContext();

            context.Employees.AddRange(
                new Employeemodel
                {
                    Employee_id = 1,
                    Name = "Rahul",
                    Email = "rahul@gmail.com",
                    Phone = 9876543210,
                    Age = 25
                },
                new Employeemodel
                {
                    Employee_id = 2,
                    Name = "Ravi",
                    Email = "ravi@gmail.com",
                    Phone = 9876543211,
                    Age = 28
                }
            );

            await context.SaveChangesAsync();

            var controller = new EmployeeController(context);


            // Act

            var result = await controller.GetEmployees();


            // Assert

            Assert.NotNull(result.Value);

            Assert.Equal(2, result.Value.Count());
        }
    }
}
