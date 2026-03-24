namespace AdvancedRelationship.Models.SchoolSystem
{
    public class Attendance
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string Status { get; set; }
        public int StudentId { get; set; }
        public Student Student { get; set;}
    }
}
