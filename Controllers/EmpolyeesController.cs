using ASPWebAPI.DTO;
using ASPWebAPI.Model;
using Microsoft.AspNetCore.Mvc;

namespace ASPWebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeesController : ControllerBase
    {
        private readonly AppDbContext _context;

        public EmployeesController(AppDbContext context)
        {
            _context = context;
        }

        // 📌 1. Create New Employee
        [HttpPost("create")]
        public IActionResult Add([FromBody] Employee employee)
        {
            // ✅ Check if email already exists
            var existingByEmail = _context.Employees.FirstOrDefault(e => e.Email == employee.Email);
            if (existingByEmail != null)
            {
                return BadRequest(new
                {
                    success = false,
                    message = $"This email '{employee.Email}' is already registered."
                });
            }

            // ✅ Save employee (Id should auto-generate)
            _context.Employees.Add(employee);
            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = $"Employee '{employee.FirstName} {employee.LastName}' created successfully!",
                employeeId = employee.Id
            });
        }

        // 📌 2. Get Employee by ID
        [HttpPost("get")]
        public IActionResult GetById([FromBody] GetByIdRequest request)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.Id == request.Id);
            if (employee == null)
                return NotFound($"Employee with ID {request.Id} not found.");

            return Ok(employee);
        }

        // 📌 3. Update Existing Employee
        [HttpPost("update")]
        public IActionResult Update([FromBody] Employee updatedEmployee)
        {
            // ✅ Find employee by ID
            var existingEmployee = _context.Employees.FirstOrDefault(e => e.Id == updatedEmployee.Id);
            if (existingEmployee == null)
            {
                return NotFound(new
                {
                    success = false,
                    message = $"Employee with ID {updatedEmployee.Id} not found."
                });
            }

            // ✅ Check for duplicate email (excluding current employee)
            bool emailTaken = _context.Employees.Any(e => e.Email == updatedEmployee.Email && e.Id != updatedEmployee.Id);
            if (emailTaken)
            {
                return BadRequest(new
                {
                    success = false,
                    message = $"Email '{updatedEmployee.Email}' is already used by another employee."
                });
            }

            // ✅ Update fields
            existingEmployee.EmployeeNumber = updatedEmployee.EmployeeNumber;
            existingEmployee.FirstName = updatedEmployee.FirstName;
            existingEmployee.LastName = updatedEmployee.LastName;
            existingEmployee.Email = updatedEmployee.Email;
            existingEmployee.Designation = updatedEmployee.Designation;
            existingEmployee.Status = updatedEmployee.Status;
            existingEmployee.Address = updatedEmployee.Address;
            existingEmployee.Description = updatedEmployee.Description;
            existingEmployee.ProfileImage = updatedEmployee.ProfileImage;

            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = $"Employee '{existingEmployee.FirstName} {existingEmployee.LastName}' updated successfully!",
                employeeId = existingEmployee.Id
            });
        }

        // 📌 4. Delete Employee by ID
        [HttpDelete("delete/{id}")]
        public IActionResult Delete(int id)
        {
            var employee = _context.Employees.FirstOrDefault(e => e.Id == id);
            if (employee == null)
                return NotFound($"Employee with ID {id} not found.");

            _context.Employees.Remove(employee);
            _context.SaveChanges();

            return Ok(new
            {
                success = true,
                message = $"Employee with ID {id} deleted successfully."
            });
        }

        // 📌 5. Get All Employees
        [HttpPost("get-all")]
        public IActionResult GetAll()
        {
            var employees = _context.Employees
                .Select(e => new
                {
                    e.Id,
                    e.EmployeeNumber,
                    e.FirstName,
                    e.LastName,
                    e.Email,
                    e.Designation,
                    e.Status,
                    e.Address,
                    Description = e.Description ?? "",
                    ProfileImage = e.ProfileImage ?? ""
                })
                .ToList();

            return Ok(employees);
        }
    }
}
