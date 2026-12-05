using ParkingGarage.Models;

namespace ParkingGarage.Interfaces
{
    public interface IParkingService
    {
        ParkingTicket ParkVehicle(Vehicle vehicle, DateTime? entryTime = null);
        ParkingTicket ExitVehicle(string licensePlate, DateTime? exitTime = null);
        List<ParkingSlot> GetAvailableSlots();
    }
}
