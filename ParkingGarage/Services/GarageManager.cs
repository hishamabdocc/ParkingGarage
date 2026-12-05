using ParkingGarage.Exceptions;
using ParkingGarage.Interfaces;
using ParkingGarage.Models;

namespace ParkingGarage.Services
{
    public class GarageManager
    {
        private readonly List<ParkingSlot> _slots;
        private readonly Dictionary<string, ParkingTicket> _activeTickets;
        private readonly List<ParkingTicket> _completedTickets;
        private readonly IFeeCalculator _feeCalculator;
        public GarageManager(List<ParkingSlot> slots, IFeeCalculator feeCalculator)
        {
            if (slots == null || slots.Count == 0)
            {
                throw new ArgumentException("Garage must have at least one parking slot.");
            }
            _slots = slots;
            _feeCalculator = feeCalculator ?? throw new ArgumentNullException(nameof(feeCalculator));
            _activeTickets = new Dictionary<string, ParkingTicket>();
            _completedTickets = new List<ParkingTicket>();
        }
        public ParkingTicket ParkVehicle(Vehicle vehicle, DateTime? entryTime = null)
        {
            if (vehicle == null)
            {
                throw new ArgumentNullException(nameof(vehicle));
            }
            if (_activeTickets.ContainsKey(vehicle.LicensePlate))
            {
                throw new DuplicateWaitObjectException($"Vehicle with license plate {vehicle.LicensePlate} is already parked.");
            }
            ParkingSlot suitableSlot = _slots
                .Where(s => !s.IsOccupied && vehicle.CanFitInSlot(s.Size))
                .OrderBy(s => s.Size)
                .FirstOrDefault();
            if (suitableSlot == null)
            {
                throw new NoAvailableSlotException($"No available parking slot for vehicle with license plate {vehicle.LicensePlate}.");
            }
            suitableSlot.OccupySlot();
            DateTime actualEntryTime = entryTime ?? DateTime.Now;
            ParkingTicket ticket = new ParkingTicket(vehicle, suitableSlot, actualEntryTime);
            _activeTickets.Add(vehicle.LicensePlate, ticket);
            return ticket;
        }
        public ParkingTicket ExitVehicle(string licensePlate, DateTime? exitTime = null)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
            {
                throw new ArgumentException("License plate cannot be null or empty.", nameof(licensePlate));
            }
            string normalizedPlate = licensePlate.Trim().ToUpper();

            if (!_activeTickets.ContainsKey(normalizedPlate))
            {
                throw new VehicleNotFoundException($"No active Vehicle found with license plate {normalizedPlate}.");
            }
            ParkingTicket ticket = _activeTickets[normalizedPlate];
            DateTime actualExitTime = exitTime ?? DateTime.Now;

            decimal totalFee = _feeCalculator.CalculateFee(ticket.Vehicle, ticket.EntryTime, actualExitTime);
            ticket.CloseTicket(actualExitTime, totalFee);

            ticket.Slot.ReleaseSlot();
            _activeTickets.Remove(normalizedPlate);
            _completedTickets.Add(ticket);

            return ticket;
        }
        public List<ParkingSlot> GetAvailableSlots()
        {
            return _slots.Where(s => !s.IsOccupied).ToList();
        }
        public List<ParkingTicket> GetActiveTickets()
        {
            return _activeTickets.Values.ToList();
        }
    }

}
