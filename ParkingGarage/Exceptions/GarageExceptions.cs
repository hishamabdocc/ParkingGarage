namespace ParkingGarage.Exceptions
{
    public class NoAvailableSlotException : Exception
    {
        public NoAvailableSlotException(string message) : base(message) { }
    }
    public class DuplicateVehicleException : Exception
    {
        public DuplicateVehicleException(string message) : base(message) { }
    }
    public class VehicleNotFoundException : Exception
    {
        public VehicleNotFoundException(string message) : base(message) { }
    }
    public class IncompatibleVehicleTypeException : Exception
    {
        public IncompatibleVehicleTypeException(string message) : base(message) { }
    }


}
