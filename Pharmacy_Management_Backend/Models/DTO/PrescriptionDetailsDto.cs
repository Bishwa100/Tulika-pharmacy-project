using System.ComponentModel.DataAnnotations.Schema;

public class PrescriptionDetailsDto
{
    public Guid PrescriptionId { get; set; }
    public Guid CustomerId { get; set; }
    //public string CustomerName { get; set; }

    public string PatientName { get; set; }
    public string DoctorName { get; set; }
    public DateTime IssuedDate { get; set; }
    public string Status { get; set; }

    // Add this for sending the URL to the frontend
    public string? ImagePath { get; set; }
    
    // Keep this for receiving uploads
    public IFormFile? ImageFile { get; set; }
}