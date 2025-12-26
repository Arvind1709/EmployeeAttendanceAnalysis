using EmployeeAttendanceAnalysis.Contract;
using EmployeeAttendanceAnalysis.DbConnection;
using EmployeeAttendanceAnalysis.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAttendanceAnalysis.Repository
{
    public class EmployeeAttendance : IEmployeeAttendanceAnalysis
    {
        private readonly DbEmployeeAttendanceAnalysis _dbEmployeeAttendanceAnalysis;
        public EmployeeAttendance(DbEmployeeAttendanceAnalysis dbEmployeeAttendanceAnalysis)
        {
            _dbEmployeeAttendanceAnalysis = dbEmployeeAttendanceAnalysis;
        }

        public IEnumerable<DepartmentModel> GetDepartmentsList()
        {
            return _dbEmployeeAttendanceAnalysis.Departments.ToList();
        }

        public IEnumerable<AttendanceModel> GetEmployeesAttendanceReport(int? Department, int? Employee, DateTime? Range)
        {

            var result = _dbEmployeeAttendanceAnalysis.Attendances.Include(Employee => Employee.Employee).ThenInclude(d=>d.Department).ToList();

            return result;



        }

        public IEnumerable<EmployeeModel> GetEmployeesList()
        {
            return _dbEmployeeAttendanceAnalysis.Employees.ToList();
        }
    }
}
