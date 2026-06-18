namespace DentalClinic.Models
{
    public class Appointment
    {
        public int Id { get; set; }
        public DateTime AppointmentDate { get; set; }
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = "Pending";

        public int PatientId { get; set; }
        public Patient? Patient { get; set; }
    }
}
