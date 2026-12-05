using ParkingGarage.Enums;

namespace ParkingGarage.Models
{
    public abstract class Vehicle
    {
        public string LicensePlate { get; private set; }
        public string Brand { get; private set; }
        public string Model { get; private set; }
        public abstract VehicleType Type { get; }
        public abstract decimal HourlyRate { get; }
        protected Vehicle(string licensePlate, string brand, string model)
        {
            if (string.IsNullOrWhiteSpace(licensePlate))
            {
                throw new ArgumentException("License plate cannot be null or empty.", nameof(licensePlate));
            }
            LicensePlate = licensePlate.Trim().ToUpper();
            Brand = brand;
            Model = model;
        }
        public abstract bool CanFitInSlot(SlotSize slotSize);
    }
}
