namespace AdvancedRelationship.Models.SchoolSystem
{
    public class Student
    {
        public int Id { get; set; }
        public string FirstName { get; set; }
        public string LastName { get; set; }
        public int DepartmentId { get; set; }
        public Department Department { get; set; }
        public ICollection<Attendance> Attendance { get; set; } = new List<Attendance>();
    }
}
