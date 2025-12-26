namespace EmployeeAttendanceAnalysis.Models
{
    public class AttendanceModel
    {
        public int Id { get; set; }
        public int EmployeeId { get; set; }
        public DateTime AttendanceDate { get; set; }
        public bool Status { get; set; }

        public EmployeeModel? Employee { get; set; }

    }
}
