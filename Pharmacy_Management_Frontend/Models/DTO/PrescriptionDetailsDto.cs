namespace Pharmacy_Management_Frontend.Models.DTO
{
    public class PrescriptionDetailsDto
    {
        public Guid PrescriptionId { get; set; }
        public Guid CustomerId { get; set; }
        public string CustomerName { get; set; }
        public string DoctorName { get; set; }
        public DateTime IssuedDate { get; set; }
        public string Status { get; set; }
        public IFormFile ImageFile { get; set; }
    }
}
