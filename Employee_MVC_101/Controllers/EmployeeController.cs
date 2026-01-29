using Employee_MVC_101.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace Employee_MVC_101.Controllers
{
    public class EmployeeController : Controller
    {
        // GET: Employee
        public ActionResult Index()
        {
            //1st method  to create object of Employee class
            //Employee employee = new Employee();
            //employee.Empno = 101;
            //employee.Name = "Nigga";
            //employee.address = "Mohali";
            //employee.salary = 50000;

            //2nd method to create object of Employee class
            //Employee employee = new Employee { Empno = 101, Name = "Nigga", address = "Mohali", salary = 50000 };

            //3rd method to create object of Employee class
            Employee employee = new Employee()
            {
                Empno = 101,
                Name = "Nigga",
                address = "Mohali",
                salary = 50000


            };
            


            return View(employee);
        }
    }
}