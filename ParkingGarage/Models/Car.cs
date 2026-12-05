using ParkingGarage.Enums;

namespace ParkingGarage.Models
{
    public class Car : Vehicle
    {
        public int DoorsCount { get; private set; }
        public override VehicleType Type => VehicleType.Car;
        public override decimal HourlyRate => 20m;
        public Car(string licensePlate, string brand, string model, int doorsCount = 4)
            : base(licensePlate, brand, model)
        {
            DoorsCount = doorsCount;
        }
        public override bool CanFitInSlot(SlotSize slotSize)
        {
            return slotSize == SlotSize.Medium || slotSize == SlotSize.Large;
        }
    }
}
