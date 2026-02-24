using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
public class EmployeesController : Controller
{
    List<Employee> employees = new List<Employee>()
    {
        new Employee { Id = 1, Name = "Ravi", Position = "Manager", Salary = 50000 },
        new Employee { Id = 2, Name = "Priya", Position = "HR", Salary = 30000 }
    };

    public IActionResult Index()
    {
        return View(employees);
    }

    public IActionResult Details(int id)
    {
        var emp = employees.FirstOrDefault(e => e.Id == id);
        return View(emp);
    }
}
