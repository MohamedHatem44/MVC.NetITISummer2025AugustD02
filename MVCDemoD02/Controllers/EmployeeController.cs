using Microsoft.AspNetCore.Mvc;
using MVCDemoD02.Models;

namespace MVCDemoD02.Controllers
{
    public class EmployeeController : Controller
    {
        /*------------------------------------------------------------------*/
        // DataBase
        static List<Employee> employees = new List<Employee>()
        {
            new Employee { Id = 1, Name = "Ahmed", Age = 26 , Salary = 1234 },
            new Employee { Id = 2, Name = "Mohamed", Age = 36 , Salary = 2234 },
            new Employee { Id = 3, Name = "Sara", Age = 46 , Salary = 4234 },
            new Employee { Id = 4, Name = "Omar", Age = 25 , Salary = 5234 },
            new Employee { Id = 5, Name = "Ali", Age = 23 , Salary = 6234 },
            new Employee { Id = 6, Name = "Mai", Age = 36 , Salary = 7234 },
            new Employee { Id = 7, Name = "Ramy", Age = 49 , Salary = 8234 },
            new Employee { Id = 8, Name = "Hamada", Age = 18 , Salary = 9234 },
            new Employee { Id = 9, Name = "Hatem", Age = 26 , Salary = 10234 },
            new Employee { Id = 10, Name = "Osama", Age = 25 , Salary = 17234 },
        };
        /*------------------------------------------------------------------*/
        // Get All Data From DataBase And Send it To View
        // Action
        // Return All Employees
        // https://localhost:7226/Controller/Action
        // https://localhost:7226/Employee/GetAll
        public IActionResult GetAll()
        {
            ViewBag.AllEmps = employees;
            return View();
        }
        /*------------------------------------------------------------------*/
        // Get Employee By Id Data From DataBase And Send it To View
        // Action
        // Return Employee By Id
        // https://localhost:7226/Controller/Action
        // https://localhost:7226/Employee/ViewDetails/id
        public IActionResult ViewDetails(int id)
        {
            var emp = employees.FirstOrDefault(e => e.Id == id);
            ViewBag.Employee = emp;
            ViewBag.Title = "Hello From Employee Details";
            return View();
        }
        /*------------------------------------------------------------------*/
        // Create New Employee
        // Action
        // Return View Create
        // Return View That Contain Form To Create
        // Just Display View
        // https://localhost:7226/Controller/Action
        // https://localhost:7226/Employee/Create
        public IActionResult Create()
        {
            return View();
        }
        /*------------------------------------------------------------------*/
        // Action
        // Actual Create
        // Create New Employee
        // Add Employee List
        public IActionResult ActualCreate(int id, string name, int age, decimal salary)
        {
            Employee employee = new Employee { Id = id, Name = name, Age = age, Salary = salary };
            employees.Add(employee);
            return RedirectToAction("GetAll");
        }
        /*------------------------------------------------------------------*/
    }
}
