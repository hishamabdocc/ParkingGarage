using ParkingGarage.Enums;

namespace ParkingGarage.Models
{
    public class Motorcycle : Vehicle
    {
        public bool HasSidecar { get; private set; }
        public override VehicleType Type => VehicleType.Motorcycle;
        public override decimal HourlyRate => 10m;
        public Motorcycle(string licensePlate, string brand, string model, bool hasSidecar = false)
            : base(licensePlate, brand, model)
        {
            HasSidecar = hasSidecar;
        }
        public override bool CanFitInSlot(SlotSize slotSize)
        {
            return true;
        }
    }
}
