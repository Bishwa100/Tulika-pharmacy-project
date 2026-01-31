using Pharmacy_Management_Backend.Models;
using Pharmacy_Management_Backend.Models.Enums;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

public class Prescription
{
    [Key]
    public Guid PrescriptionId { get; set; }

    [Required]
    public Guid CustomerId { get; set; }
    public User User { get; set; }
    public Guid? PhId { get; set; }
    public Pharmacist? Pharmacist { get; set; }

    public string PatientName { get; set; }
    public string DoctorName { get; set; }
    public DateTime IssuedDate { get; set; }

    // Use the Enum here
    public PrescriptionStatus Status { get; set; } = PrescriptionStatus.Pending;
    public string ImagePath { get; set; }
    [NotMapped]
    public IFormFile ImageFile { get; set; }
    
}