using ParkingGarage.Enums;

namespace ParkingGarage.Models
{
    public class Truck : Vehicle
    {
        public double MaxLoadTons { get; private set; }
        public override VehicleType Type => VehicleType.Truck;
        public override decimal HourlyRate => 40m;
        public Truck(string licensePlate, string brand, string model, double maxLoadTons = 5.0)
            : base(licensePlate, brand, model)
        {
            MaxLoadTons = maxLoadTons;
        }
        public override bool CanFitInSlot(SlotSize slotSize)
        {
            return slotSize == SlotSize.Large;
        }
    }
}
