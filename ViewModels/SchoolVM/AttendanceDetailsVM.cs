namespace AdvancedRelationship.ViewModels.SchoolVM
{
    public class AttendanceDetailsVM
    {
        public int Id { get; set; }
        public DateTime Date { get; set; }
        public string status { get; set; }
        public string StudentFirstName { get; set; }
        public string StudentLastName { get; set; }
        public int StudentId { get; set; }
    }
}
