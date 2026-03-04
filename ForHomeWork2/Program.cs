using ForHomeWork.DataAccess;
using ForHomeWork.Entities;
namespace ForHomeWork
{
    public class Program
    {
        static void Start(TrainOneToOneDbContext context)
        {
            var driver = new Driver { FullName = "Ali Valiyev", LicenseNumber = "AZE-99" };
            context.Drivers.Add(driver);
            context.SaveChanges();
            var train = new Train { TrainNumber = "Express-101", Capacity = 50, DriverId = driver.Id };
            context.Trains.Add(train);
            context.SaveChanges();
            string station = "Kurdemir";
            DateTime time = new DateTime(2026, 03, 10, 11, 0, 0);
            bool hasConflict = context.WaitPoints.Any(w => w.StationName == station && w.ArrivalTime == time);
            if (!hasConflict)
            {
                context.WaitPoints.Add(new WaitPoint { StationName = station, ArrivalTime = time, TrainId = train.Id });
                context.SaveChanges();
                Console.WriteLine($"Stansiyaya saat {time} ucun qatar teyin edildi.");
            }
            else
            {
                Console.WriteLine("Bu saatda hemin stansiyada basqa qatar var!");
            }
            context.Tickets.Add(new Ticket { PassengerName = "Elvin Qasimov", Price = 15.50m, TrainId = train.Id });
            context.SaveChanges();
            Console.WriteLine("---Qatar Detallari---");
            var allTrains = context.Trains.ToList();
            foreach (var tr in allTrains)
            {
                Console.WriteLine($"Qatar: {tr.TrainNumber}");
                Console.WriteLine($"Surucu: {tr.Driver.FullName}");
                var wPoints = context.WaitPoints.Where(w => w.TrainId == tr.Id).ToList();
                Console.WriteLine($"Dayanacaq sayi: {wPoints.Count}");
                foreach (var wp in wPoints)
                {
                    Console.WriteLine($"- {wp.StationName} ({wp.ArrivalTime})");
                }
                var tickets = context.Tickets.Where(t => t.TrainId == tr.Id).ToList();
                Console.WriteLine($"Satilmis bilet sayi: {tickets.Count}");
            }
        }
        static void Main(string[] args)
        {
            using (var context = new TrainOneToOneDbContext())
            {
                Start(context);
            }
        }
    }
}
