using EmployeeHub.Web.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using EmployeeHub.Web.Models;

namespace EmployeeHub.Web.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly ApplicationDbContext _context;

        public EmployeeController(ApplicationDbContext context)
        {
            _context = context;
        }

        // GET: Employee
        public async Task<IActionResult> Index(
     string searchString,
     int? departmentId,
     string sortOrder,
     int pageNumber = 1)
        {
            int pageSize = 5;

            // Sorting links
            ViewBag.NameSort = sortOrder == "name"
                ? "name_desc" : "name";

            ViewBag.SalarySort = sortOrder == "salary"
                ? "salary_desc" : "salary";

            ViewBag.DateSort = sortOrder == "date"
                ? "date_desc" : "date";

            // Base query
            var employees = _context.Employees
                .Include(e => e.Department)
                .AsQueryable();

            // Search
            if (!string.IsNullOrEmpty(searchString))
            {
                employees = employees.Where(e =>
                    e.FirstName.Contains(searchString) ||
                    e.LastName.Contains(searchString) ||
                    e.Email.Contains(searchString));
            }

            // Department filter
            if (departmentId.HasValue)
            {
                employees = employees.Where(e =>
                    e.DepartmentId == departmentId.Value);
            }

            // Sorting
            employees = sortOrder switch
            {
                "name" => employees.OrderBy(e => e.FirstName),

                "name_desc" => employees.OrderByDescending(e => e.FirstName),

                "salary" => employees.OrderBy(e => e.Salary),

                "salary_desc" => employees.OrderByDescending(e => e.Salary),

                "date" => employees.OrderBy(e => e.JoiningDate),

                "date_desc" => employees.OrderByDescending(e => e.JoiningDate),

                _ => employees.OrderBy(e => e.EmployeeId)
            };

            // Total records
            int totalRecords = await employees.CountAsync();

            // Total pages
            int totalPages = (int)Math.Ceiling(
                totalRecords / (double)pageSize);

            // Pagination
            var employeeList = await employees
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            // Department dropdown
            ViewBag.Departments = await _context.Departments
                .Where(d => d.IsActive)
                .ToListAsync();

            // Preserve filter values
            ViewBag.SearchString = searchString;
            ViewBag.DepartmentId = departmentId;
            ViewBag.CurrentSort = sortOrder;

            // Pagination information
            ViewBag.CurrentPage = pageNumber;
            ViewBag.TotalPages = totalPages;

            return View(employeeList);
        }


        public async Task<IActionResult> Create()
        {
            ViewBag.DepartmentId = new SelectList(
                await _context.Departments.ToListAsync(),
                "DepartmentId",
                "DepartmentName"
            );

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(Employee employee)
        {
            if (ModelState.IsValid)
            {
                _context.Employees.Add(employee);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.DepartmentId = new SelectList(
                await _context.Departments.ToListAsync(),
                "DepartmentId",
                "DepartmentName",
                employee.DepartmentId
            );

            return View(employee);
        }

        public async Task<IActionResult> Edit(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            ViewBag.DepartmentId = new SelectList(
                await _context.Departments.ToListAsync(),
                "DepartmentId",
                "DepartmentName",
                employee.DepartmentId
            );

            return View(employee);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, Employee employee)
        {
            if (id != employee.EmployeeId)
            {
                return NotFound();
            }

            if (ModelState.IsValid)
            {
                _context.Employees.Update(employee);

                await _context.SaveChangesAsync();

                return RedirectToAction(nameof(Index));
            }

            ViewBag.DepartmentId = new SelectList(
                await _context.Departments.ToListAsync(),
                "DepartmentId",
                "DepartmentName",
                employee.DepartmentId
            );

            return View(employee);
        }
        public async Task<IActionResult> Delete(int? id)
        {
            if (id == null)
            {
                return NotFound();
            }

            var employee = await _context.Employees
                .Include(e => e.Department)
                .FirstOrDefaultAsync(e => e.EmployeeId == id);

            if (employee == null)
            {
                return NotFound();
            }

            return View(employee);
        }


        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var employee = await _context.Employees.FindAsync(id);

            if (employee == null)
            {
                return NotFound();
            }

            _context.Employees.Remove(employee);

            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Index));
        }


    }
}