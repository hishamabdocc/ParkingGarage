using ParkingGarage.Enums;
using ParkingGarage.Interfaces;
using ParkingGarage.Models;
using ParkingGarage.Services;

namespace ParkingGarageSystem
{
    class Program
    {
        static void Main(string[] args)
        {
            List<ParkingSlot> initialSlots = new List<ParkingSlot>
            {
                new ParkingSlot("S-01", SlotSize.Small),
                new ParkingSlot("S-02", SlotSize.Small),
                new ParkingSlot("M-01", SlotSize.Medium),
                new ParkingSlot("M-02", SlotSize.Medium),
                new ParkingSlot("L-01", SlotSize.Large)
            };

            IFeeCalculator feeCalculator = new StandardFeeCalculator();
            GarageManager garage = new GarageManager(initialSlots, feeCalculator);

            bool isRunning = true;

            while (isRunning)
            {
                Console.Clear();
                Console.WriteLine("==========================================");
                Console.WriteLine("       SMART PARKING GARAGE SYSTEM        ");
                Console.WriteLine("==========================================");
                Console.WriteLine("1. Park a Vehicle (Check-In)");
                Console.WriteLine("2. Exit a Vehicle (Check-Out)");
                Console.WriteLine("3. View Available Slots");
                Console.WriteLine("4. View Parked Vehicles (Active Tickets)");
                Console.WriteLine("5. Search Vehicle by License Plate");
                Console.WriteLine("6. View Daily Revenue Report");
                Console.WriteLine("7. Exit Program");
                Console.WriteLine("==========================================");
                Console.Write("Choose an option (1-7): ");
                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            HandleCheckIn(garage);
                            break;
                        case "2":
                            HandleCheckOut(garage);
                            break;
                        case "3":
                            ShowAvailableSlots(garage);
                            break;
                        case "4":
                            ShowActiveVehicles(garage);
                            break;
                        case "5":
                            HandleSearchByPlate(garage);
                            break;
                        case "6":
                            ShowDailyRevenue(garage);
                            break;
                        case "7":
                            isRunning = false;
                            Console.WriteLine("Shutting down system. Goodbye!");
                            continue;
                        default:
                            Console.WriteLine("[!] Invalid choice. Please enter a number between 1 and 7.");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"\n[ERROR] {ex.Message}");
                }

                Console.WriteLine("\nPress any key to return to the main menu...");
                Console.ReadKey();
            }
        }

        static void HandleCheckIn(GarageManager garage)
        {
            Console.WriteLine("--- Park a New Vehicle ---");
            Console.WriteLine("Select Vehicle Type: [1] Motorcycle  [2] Car  [3] Truck");
            Console.Write("Type: ");
            string typeChoice = Console.ReadLine();

            Console.Write("Enter License Plate: ");
            string plate = Console.ReadLine();

            Console.Write("Enter Brand: ");
            string brand = Console.ReadLine();

            Console.Write("Enter Model: ");
            string model = Console.ReadLine();

            Vehicle vehicle = null;

            switch (typeChoice)
            {
                case "1":
                    vehicle = new Motorcycle(plate, brand, model);
                    break;
                case "2":
                    vehicle = new Car(plate, brand, model);
                    break;
                case "3":
                    vehicle = new Truck(plate, brand, model);
                    break;
                default:
                    throw new ArgumentException("Invalid vehicle type selected.");
            }

            ParkingTicket ticket = garage.ParkVehicle(vehicle);

            Console.WriteLine("\n[SUCCESS] Vehicle Parked!");
            Console.WriteLine($"Ticket ID   : {ticket.TicketId}");
            Console.WriteLine($"Assigned Slot: {ticket.Slot.SlotId} ({ticket.Slot.Size})");
            Console.WriteLine($"Entry Time  : {ticket.EntryTime:yyyy-MM-dd hh:mm:ss tt}");
        }

        static void HandleCheckOut(GarageManager garage)
        {
            Console.WriteLine("--- Vehicle Check-Out ---");
            Console.Write("Enter License Plate to exit: ");
            string plate = Console.ReadLine();

            Console.Write("Simulate hours parked? (Press Enter for real-time, or type hours e.g. 2.5): ");
            string hoursInput = Console.ReadLine();

            DateTime? customExitTime = null;
            if (!string.IsNullOrWhiteSpace(hoursInput) && double.TryParse(hoursInput, out double simulatedHours))
            {
                customExitTime = DateTime.Now.AddHours(simulatedHours);
            }

            ParkingTicket ticket = garage.ExitVehicle(plate, customExitTime);
            TimeSpan duration = ticket.ExitTime.Value - ticket.EntryTime;

            Console.WriteLine("\n[SUCCESS] Check-Out Complete!");
            Console.WriteLine($"Vehicle      : {ticket.Vehicle.Brand} {ticket.Vehicle.Model} ({ticket.Vehicle.LicensePlate})");
            Console.WriteLine($"Freed Slot   : {ticket.Slot.SlotId}");
            Console.WriteLine($"Duration     : {Math.Round(duration.TotalMinutes, 1)} minutes");
            Console.WriteLine($"Total Fee    : {ticket.TotalFee} EGP");
        }

        static void ShowAvailableSlots(GarageManager garage)
        {
            var available = garage.GetAvailableSlots();
            Console.WriteLine($"--- Available Slots ({available.Count}) ---");

            if (available.Count == 0)
            {
                Console.WriteLine("Garage is currently FULL!");
                return;
            }

            foreach (var slot in available)
            {
                Console.WriteLine($"- Slot {slot.SlotId} | Size: {slot.Size}");
            }
        }

        static void ShowActiveVehicles(GarageManager garage)
        {
            var active = garage.GetActiveTickets();
            Console.WriteLine($"--- Currently Parked Vehicles ({active.Count}) ---");

            if (active.Count == 0)
            {
                Console.WriteLine("No vehicles currently in the garage.");
                return;
            }

            foreach (var t in active)
            {
                Console.WriteLine($"- [{t.Vehicle.Type}] {t.Vehicle.LicensePlate} ({t.Vehicle.Brand}) -> Slot {t.Slot.SlotId} | Since: {t.EntryTime:hh:mm tt}");
            }
        }
        static void HandleSearchByPlate(GarageManager garage)
        {
            Console.WriteLine("--- Search Vehicle by Plate ---");
            Console.Write("Enter License Plate: ");
            string plate = Console.ReadLine();

            ParkingTicket ticket = garage.FindVehicleByPlate(plate);
            Console.WriteLine("\n[FOUND] Vehicle Details:");
            Console.WriteLine($"Ticket ID  : {ticket.TicketId}");
            Console.WriteLine($"Vehicle    : [{ticket.Vehicle.Type}] {ticket.Vehicle.Brand} {ticket.Vehicle.Model} ({ticket.Vehicle.LicensePlate})");
            Console.WriteLine($"Parked Slot: {ticket.Slot.SlotId} ({ticket.Slot.Size})");
            Console.WriteLine($"Entry Time : {ticket.EntryTime:yyyy-MM-dd hh:mm:ss tt}");
        }

        static void ShowDailyRevenue(GarageManager garage)
        {
            DateTime today = DateTime.Now.Date;
            var report = garage.GetDailyRevenueReport(today);

            Console.WriteLine($"--- Daily Revenue Report ({today:yyyy-MM-dd}) ---");
            Console.WriteLine($"Completed Check-Outs : {report.TotalVehicles}");
            Console.WriteLine($"Total Revenue Earned : {report.TotalRevenue} EGP");
        }
    }
}
