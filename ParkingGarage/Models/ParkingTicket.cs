namespace ParkingGarage.Models
{
    public class ParkingTicket
    {
        public string TicketId { get; private set; }
        public Vehicle Vehicle { get; private set; }
        public ParkingSlot Slot { get; private set; }
        public DateTime EntryTime { get; private set; }
        public DateTime? ExitTime { get; private set; }
        public decimal TotalFee { get; private set; }
        public ParkingTicket(Vehicle vehicle, ParkingSlot slot, DateTime entryTime)
        {
            TicketId = Guid.NewGuid().ToString().Substring(0, 8).ToUpper();
            Vehicle = vehicle ?? throw new ArgumentNullException(nameof(vehicle));
            Slot = slot ?? throw new ArgumentNullException(nameof(slot));
            EntryTime = entryTime;
        }
        public void CloseTicket(DateTime exitTime, decimal totalFee)
        {
            if (exitTime < EntryTime)
            {
                throw new ArgumentException("Exit time cannot be earlier than entry time.", nameof(exitTime));
            }
            ExitTime = exitTime;
            TotalFee = totalFee;
        }
    }
}
