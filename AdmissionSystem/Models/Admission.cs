namespace AdmissionSystem.Models
{
    public class Admission
    {
        public int AdmissionId { get; set; }
        public int StudentId { get; set; }
        public int CourseId { get; set; }
        public string? Status { get; set; }
    }
}
