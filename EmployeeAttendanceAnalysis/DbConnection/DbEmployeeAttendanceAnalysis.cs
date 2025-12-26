using EmployeeAttendanceAnalysis.Models;
using Microsoft.EntityFrameworkCore;

namespace EmployeeAttendanceAnalysis.DbConnection
{
    public class DbEmployeeAttendanceAnalysis : DbContext
    {
        public DbEmployeeAttendanceAnalysis(DbContextOptions<DbEmployeeAttendanceAnalysis> options) : base(options)
        {

        }
        public DbSet<DepartmentModel> Departments { get; set; }
        public DbSet<EmployeeModel> Employees { get; set; }
        public DbSet<AttendanceModel> Attendances { get; set; }
    }
}
