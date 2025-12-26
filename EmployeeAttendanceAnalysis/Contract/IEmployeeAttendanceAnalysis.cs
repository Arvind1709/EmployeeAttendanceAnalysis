using EmployeeAttendanceAnalysis.Models;
using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace EmployeeAttendanceAnalysis.Contract
{
    public interface IEmployeeAttendanceAnalysis
    {
        
        public IEnumerable<AttendanceModel> GetEmployeesAttendanceReport(int? Department, int? Employee, DateTime? Range);
        

        public IEnumerable<DepartmentModel> GetDepartmentsList();
        public IEnumerable<EmployeeModel> GetEmployeesList();
    }
}
