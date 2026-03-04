using System.ComponentModel.DataAnnotations;
namespace ForHomeWork.Entities
{
    public class Driver
    {
        public int Id { get; set; }
        [Required]
        [MaxLength(100)]
        public string? FullName { get; set; }
        public string? LicenseNumber { get; set; }
    }
}
