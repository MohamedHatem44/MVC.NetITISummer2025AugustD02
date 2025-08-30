using Microsoft.AspNetCore.Mvc;
using MVCDemoD02.Models;

namespace MVCDemoD02.Controllers
{
    public class DepartmentController : Controller
    {
        /*------------------------------------------------------------------*/
        // DataBase
        static List<Department> departments = new List<Department>()
        {
            new Department {  DeptId = 1 , DeptName = "SD" },
            new Department {  DeptId = 2 , DeptName = "UI" },
            new Department {  DeptId = 3 , DeptName = "Mob" },
            new Department {  DeptId = 4 , DeptName = "Network" },
        };
        /*------------------------------------------------------------------*/
        // Get All Departments
        // ViewModel To Pass Data From Controller To View
        public  IActionResult GetAll()
        {
            return View(departments);
        }
        /*------------------------------------------------------------------*/
        public IActionResult ViewDetails(int id)
        {
            var dept = departments.FirstOrDefault(e => e.DeptId == id);
            return View(dept);
        }
        /*------------------------------------------------------------------*/
        public IActionResult Create()
        {
            return View();
        }
        /*------------------------------------------------------------------*/
        public IActionResult ActualCreate(Department department)
        {
            departments.Add(department);
            return RedirectToAction("GetAll");
        }
        /*------------------------------------------------------------------*/
    }
}
