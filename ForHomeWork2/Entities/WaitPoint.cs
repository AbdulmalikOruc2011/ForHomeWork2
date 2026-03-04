namespace ForHomeWork.Entities
{
    public class WaitPoint
    {
        public int Id { get; set; }
        public string? StationName { get; set; }
        public DateTime ArrivalTime { get; set; }
        public int TrainId { get; set; }
        public virtual Train? Train { get; set; }
    }
}
