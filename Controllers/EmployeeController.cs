using ASP_CORE_CRUDE_CodeFirst.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ASP_CORE_CRUDE_CodeFirst.Controllers
{
    public class EmployeeController : Controller
    {
        private readonly EmployeeDBContext _Db;
        public EmployeeController(EmployeeDBContext context)
        {
            this._Db = context;
        }
        public async Task<IActionResult> Index()
        {
            var employees = await _Db.Employees.ToListAsync();
            return View(employees);
        }

        public async Task<IActionResult> Create()
        {
            return View();
        }
        [HttpPost]
        public async Task<IActionResult> Create(Employee obj)
        {
            if (ModelState.IsValid)
            {
                _Db.Add(obj);
                await _Db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee Added";
                return RedirectToAction("Index");
            }
            return View(obj);
        }

        public async Task<IActionResult> Edit(int id)
        {
            var employee = await _Db.Employees.FindAsync(id);
            if(employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(int id, Employee Obj)
        {
            if(id !=Obj.Emp_Id)
            {
                return NotFound();
            }
            if(ModelState.IsValid) 
            {
                _Db.Update(Obj);
                await _Db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee Updated";
                return RedirectToAction("Index");

            }
            return View(Obj);
        }

        public async Task<IActionResult> Details(int id)
        {
            var employee = await _Db.Employees.FindAsync(id);
            if (employee == null)
            {
                return NotFound();
            }
            return View(employee);
        }

        public async Task<IActionResult> Delete(int id) 
        {
            var employee = await _Db.Employees.FindAsync(id);
            if(employee != null)
            {
                _Db.Employees.Remove(employee);
                await _Db.SaveChangesAsync();
                TempData["SuccessMessage"] = "Employee Deleted Successfully";
            }
            else
            {
                TempData["SuccessMessage"] = "Employee Not Found";
            }
            return RedirectToAction("Index");
        }


    }
}
