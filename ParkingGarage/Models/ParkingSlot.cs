using ParkingGarage.Enums;

namespace ParkingGarage.Models
{
    public class ParkingSlot
    {
        public string SlotId { get; private set; }
        public SlotSize Size { get; private set; }
        public bool IsOccupied { get; private set; }

        public ParkingSlot(string slotId, SlotSize size)
        {
            if (string.IsNullOrWhiteSpace(slotId))
            {
                throw new ArgumentException("Slot ID cannot be null or empty.", nameof(slotId));
            }
            SlotId = slotId;
            Size = size;
            IsOccupied = false;
        }
        public void OccupySlot()
        {
            if (IsOccupied)
            {
                throw new InvalidOperationException($"Parking slot {SlotId} is already occupied.");
            }
            IsOccupied = true;
        }
        public void ReleaseSlot()
        {
            if (!IsOccupied)
            {
                throw new InvalidOperationException($"Parking slot {SlotId} is already empty.");
            }
            IsOccupied = false;
        }
    }
}
