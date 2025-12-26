using EmployeeAttendanceAnalysis.Contract;
using Microsoft.AspNetCore.Mvc;

namespace EmployeeAttendanceAnalysis.Controllers
{
    public class AttendanceController : Controller
    {
        private readonly IEmployeeAttendanceAnalysis _employeeAttendanceAnalysis;
        public AttendanceController(IEmployeeAttendanceAnalysis employeeAttendanceAnalysis)
        {
            _employeeAttendanceAnalysis = employeeAttendanceAnalysis;
        }
        private void Dropdown()
        {
            ViewBag.Departments = _employeeAttendanceAnalysis.GetDepartmentsList();
            ViewBag.Employees = _employeeAttendanceAnalysis.GetEmployeesList();
        }
        [HttpGet]
        public IActionResult Index(int departmentFilter)
        {
            Dropdown();
            var result = _employeeAttendanceAnalysis.GetEmployeesAttendanceReport(1, 1, DateTime.Now);
            return View(result);
        }
    }
}
