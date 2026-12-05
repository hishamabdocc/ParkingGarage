using ParkingGarage.Interfaces;
using ParkingGarage.Models;

namespace ParkingGarage.Services
{
    public class StandardFeeCalculator : IFeeCalculator
    {
        public decimal CalculateFee(Vehicle vehicle, DateTime entryTime, DateTime exitTime)
        {
            if (exitTime < entryTime)
            {
                throw new ArgumentException("Exit time cannot be earlier than entry time.");
            }
            TimeSpan duration = exitTime - entryTime;
            double totalHours = duration.TotalHours;
            double billedHours = totalHours <= 0 ? 1 : Math.Ceiling(totalHours);
            return (decimal)billedHours * vehicle.HourlyRate;
        }
    }
}
