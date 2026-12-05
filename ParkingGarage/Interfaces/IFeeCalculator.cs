using ParkingGarage.Models;

namespace ParkingGarage.Interfaces
{
    public interface IFeeCalculator
    {
        decimal CalculateFee(Vehicle vehicle, DateTime entryTime, DateTime exitTime);
    }
}
