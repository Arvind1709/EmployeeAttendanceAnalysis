namespace EmployeeAttendanceAnalysis.Models
{
    public class EmployeeModel
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public int DepartmentId { get; set; }

        public DepartmentModel? Department { get; set; }

    }
}
