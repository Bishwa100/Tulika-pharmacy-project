using Pharmacy_Management_Backend.Models.Enums;

public class UpdatePharmacistDto
{
    public string Name { get; set; }
    public string Specialization { get; set; }
    public string Phone { get; set; }
    public PharmacistStatus Status { get; set; }
}