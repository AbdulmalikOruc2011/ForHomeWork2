namespace ForHomeWork.Entities
{
    public class Ticket
    {
        public int Id { get; set; }
        public string? PassengerName { get; set; }
        public decimal Price { get; set; }
        public int TrainId { get; set; }
        public virtual Train? Train { get; set; }
    }
}
