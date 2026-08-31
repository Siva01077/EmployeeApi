using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using EMPLOYEEAPIPROJECT.EmDbcontext;
using EMPLOYEEAPIPROJECT.Model;

namespace EMPLOYEEAPIPROJECT.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {
        private readonly EmployeeDbContext _context;

        public EmployeeController(EmployeeDbContext context)
        {
            _context = context;
        }

        // GET: api/Employee
        [HttpGet]
        public async Task<ActionResult<IEnumerable<Employeemodel>>> GetEmployees()
        {
            return await _context.Employees.ToListAsync();
        }

        // GET: api/Employee/5
        [HttpGet("{id}")]
        public async Task<ActionResult<Employeemodel>> GetEmployeemodel(int id)
        {
            var employeemodel = await _context.Employees.FindAsync(id);

            if (employeemodel == null)
            {
                return NotFound();
            }

            return employeemodel;
        }

        // PUT: api/Employee/5
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPut("{id}")]
        public async Task<IActionResult> PutEmployeemodel(int id, Employeemodel employeemodel)
        {
            if (id != employeemodel.Employee_id)
            {
                return BadRequest();
            }

            _context.Entry(employeemodel).State = EntityState.Modified;

            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateConcurrencyException)
            {
                if (!EmployeemodelExists(id))
                {
                    return NotFound();
                }
                else
                {
                    throw;
                }
            }

            return NoContent();
        }

        // POST: api/Employee
        // To protect from overposting attacks, see https://go.microsoft.com/fwlink/?linkid=2123754
        [HttpPost]
        public async Task<ActionResult<Employeemodel>> PostEmployeemodel(Employeemodel employeemodel)
        {
            _context.Employees.Add(employeemodel);
            await _context.SaveChangesAsync();

            return CreatedAtAction("GetEmployeemodel", new { id = employeemodel.Employee_id }, employeemodel);
        }

        // DELETE: api/Employee/5
        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteEmployeemodel(int id)
        {
            var employeemodel = await _context.Employees.FindAsync(id);
            if (employeemodel == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employeemodel);
            await _context.SaveChangesAsync();

            return NoContent();
        }

        private bool EmployeemodelExists(int id)
        {
            return _context.Employees.Any(e => e.Employee_id == id);
        }
    }
}
