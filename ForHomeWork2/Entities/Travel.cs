namespace ForHomeWork.Entities
{
    public class Travel
    {
        public int Id { get; set; }
        public string? From { get; set; }
        public string? To { get; set; }
        public DateTime DepartureTime { get; set; }
        public int TrainId { get; set; }
        public virtual Train? Train { get; set; }
        public virtual ICollection<WaitPoint> WaitPoints { get; set; } = new List<WaitPoint>();
    }
}
