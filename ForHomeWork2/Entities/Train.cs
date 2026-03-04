using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
namespace ForHomeWork.Entities
{
    public class Train
    {
        public int Id { get; set; }
        [Required]
        public string? TrainNumber { get; set; }
        public int Capacity { get; set; }

        [ForeignKey("DriverID")]
        public int DriverId { get; set; }
        public virtual Driver? Driver { get; set; }
    }
}
