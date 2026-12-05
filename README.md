# Smart Parking Garage Management System

A console-based **Parking Garage Management System** implemented in **C#** applying **Object-Oriented Programming (OOP)** principles and SOLID design practices. The system automates vehicle check-in, best-fit slot allocation, real-time occupancy tracking, and ceiling-based fee calculation while enforcing strict operational business rules.

---

## Table of Contents
1. [Problem Overview](#problem-overview)
2. [System Architecture & OOP Design](#system-architecture--oop-design)
3. [Class Diagram](#class-diagram)
4. [Pricing & Allocation Rules](#pricing--allocation-rules)
5. [Business Rules & Edge Case Handling](#business-rules--edge-case-handling)
6. [Project Structure](#project-structure)
7. [Getting Started & Execution Scenarios](#getting-started--execution-scenarios)

---

## Problem Overview
Manual parking garage operations suffer from duplicate vehicle entries, inefficient space allocation (e.g., assigning oversized slots to small vehicles or admitting vehicles with no compatible space), miscalculated parking fees, and lack of real-time slot visibility. This system resolves these issues by managing the complete lifecycle of a vehicle from check-in to check-out with strict domain validation.

---

## System Architecture & OOP Design

The codebase is organized into decoupled layers to ensure maintainability and extensibility:

* **Abstraction (`Vehicle`):** Defined as an `abstract` base class encapsulating common vehicle attributes (`LicensePlate`, `Brand`, `Model`) and enforcing subclasses to implement `HourlyRate` and `CanFitIn(SlotSize)`.
* **Inheritance (`Motorcycle`, `Car`, `Truck`):** Concrete vehicle classes inherit from `Vehicle` and introduce specialized properties (`HasSidecar`, `DoorsCount`, `MaxLoadTons`).
* **Polymorphism:** Fee calculation and slot compatibility checks rely on overridden members (`HourlyRate` and `CanFitIn`), eliminating conditional type-checking inside service classes.
* **Encapsulation:** State transitions are strictly controlled. Properties such as `ParkingSlot.IsOccupied` and `ParkingTicket.TotalFee` use `private set` and can only be modified via domain methods (`Occupy()`, `Release()`, `CloseTicket()`).
* **Interfaces & Dependency Inversion (`IFeeCalculator`, `IParkingService`):** Pricing logic and parking operations are abstracted behind interfaces, allowing alternative pricing models (e.g., subscriptions or discounts) to be injected without modifying `GarageManager`.
* **Collections & Custom Exceptions:** Active parking sessions are indexed in a `Dictionary<string, ParkingTicket>` keyed by normalized license plate for $O(1)$ lookup and duplicate prevention. Domain-specific exceptions (`DuplicateVehicleException`, `NoAvailableSlotException`, `VehicleNotFoundException`, `IncompatibleSlotSizeException`) handle invalid operations explicitly.

---

## Class Diagram

> Note: A high-resolution export of this diagram is also available under `docs/ClassDiagram.png`.

```mermaid
classDiagram
    class VehicleType {
        <<enumeration>>
        Motorcycle
        Car
        Truck
    }

    class SlotSize {
        <<enumeration>>
        Small
        Medium
        Large
    }

    class Vehicle {
        <<abstract>>
        +string LicensePlate
        +string Brand
        +string Model
        +VehicleType Type*
        +decimal HourlyRate*
        +CanFitIn(SlotSize slotSize)* bool
    }

    class Motorcycle {
        +bool HasSidecar
        +VehicleType Type
        +decimal HourlyRate
        +CanFitIn(SlotSize slotSize) bool
    }

    class Car {
        +int DoorsCount
        +VehicleType Type
        +decimal HourlyRate
        +CanFitIn(SlotSize slotSize) bool
    }

    class Truck {
        +double MaxLoadTons
        +VehicleType Type
        +decimal HourlyRate
        +CanFitIn(SlotSize slotSize) bool
    }

    class ParkingSlot {
        +string SlotId
        +SlotSize Size
        +bool IsOccupied
        +Occupy() void
        +Release() void
    }

    class ParkingTicket {
        +string TicketId
        +Vehicle Vehicle
        +ParkingSlot Slot
        +DateTime EntryTime
        +DateTime? ExitTime
        +decimal TotalFee
        +CloseTicket(DateTime exitTime, decimal fee) void
    }

    class IFeeCalculator {
        <<interface>>
        +CalculateFee(Vehicle vehicle, DateTime entryTime, DateTime exitTime) decimal
    }

    class StandardFeeCalculator {
        +CalculateFee(Vehicle vehicle, DateTime entryTime, DateTime exitTime) decimal
    }

    class IParkingService {
        <<interface>>
        +ParkVehicle(Vehicle vehicle, DateTime? entryTime) ParkingTicket
        +ExitVehicle(string licensePlate, DateTime? exitTime) ParkingTicket
        +GetAvailableSlots() List~ParkingSlot~
    }

    class GarageManager {
        -List~ParkingSlot~ _slots
        -Dictionary~string, ParkingTicket~ _activeTickets
        -List~ParkingTicket~ _completedTickets
        -IFeeCalculator _feeCalculator
        +ParkVehicle(Vehicle vehicle, DateTime? entryTime) ParkingTicket
        +ExitVehicle(string licensePlate, DateTime? exitTime) ParkingTicket
        +GetAvailableSlots() List~ParkingSlot~
        +GetActiveTickets() List~ParkingTicket~
    }

    Vehicle <|-- Motorcycle
    Vehicle <|-- Car
    Vehicle <|-- Truck
    IFeeCalculator <|.. StandardFeeCalculator
    IParkingService <|.. GarageManager
    ParkingTicket o-- Vehicle
    ParkingTicket o-- ParkingSlot
    GarageManager o-- ParkingSlot
    GarageManager o-- ParkingTicket
    GarageManager --> IFeeCalculator
```

---

## Pricing & Allocation Rules

| Vehicle Type | Hourly Rate | Compatible Slot Sizes | Allocation Priority |
| :--- | :--- | :--- | :--- |
| **Motorcycle** | 10 EGP / Hour | Small, Medium, Large | Small -> Medium -> Large |
| **Car** | 20 EGP / Hour | Medium, Large | Medium -> Large |
| **Truck** | 40 EGP / Hour | Large | Large only |

* **Billing Policy:** Any fraction of an hour is rounded up to the next full hour using `Math.Ceiling(totalHours)`, with a minimum billable duration of 1 hour.

---

## Business Rules & Edge Case Handling

| Business Rule / Edge Case | System Behavior & Architectural Decision |
| :--- | :--- |
| **Garage is completely full** | `ParkVehicle` throws `NoAvailableSlotException` and aborts ticket generation. |
| **No compatible slot size available** | `CanFitIn` filters out undersized slots. If only smaller slots remain (e.g., `Small` slots free when a `Truck` arrives), `NoAvailableSlotException` is thrown. |
| **Best-Fit Slot Allocation** | Compatible unoccupied slots are sorted ascending by size (`OrderBy(s => s.Size)`), preserving `Large` and `Medium` slots for larger vehicles whenever possible. |
| **Duplicate vehicle check-in** | License plates are normalized (`Trim().ToUpper()`). Attempting to park a plate already present in `_activeTickets` throws `DuplicateVehicleException`. |
| **Exiting a non-existent vehicle** | `ExitVehicle` validates plate existence in `_activeTickets` and throws `VehicleNotFoundException` if not found. |
| **Releasing an already empty slot** | `ParkingSlot.Release()` verifies `IsOccupied == true` before releasing, throwing `InvalidOperationException` otherwise. |
| **Sub-hour parking duration** | Durations under 60 minutes (including 0-second check-out) are billed as 1 full hour. |
| **Zero-slot garage initialization** | `GarageManager` constructor validates `slots != null && slots.Count > 0`, throwing `ArgumentException` immediately. |
| **Invalid exit timestamp** | Both `StandardFeeCalculator` and `ParkingTicket.CloseTicket` reject `exitTime < entryTime` with an `ArgumentException`. |

---

## Project Structure

```text
ParkingGarageSystem/
├── docs/
│   └── ClassDiagram.png
├── Enums/
│   ├── SlotSize.cs
│   └── VehicleType.cs
├── Exceptions/
│   └── GarageExceptions.cs
├── Interfaces/
│   ├── IFeeCalculator.cs
│   └── IParkingService.cs
├── Models/
│   ├── Car.cs
│   ├── Motorcycle.cs
│   ├── ParkingSlot.cs
│   ├── ParkingTicket.cs
│   ├── Truck.cs
│   └── Vehicle.cs
├── Services/
│   ├── GarageManager.cs
│   └── StandardFeeCalculator.cs
├── Program.cs
└── README.md
```

---

## Getting Started & Execution Scenarios

### Prerequisites
* .NET SDK 6.0 or higher

### Running the Application
```bash
git clone [https://github.com/](https://github.com/)<your-username>/ParkingGarageSystem.git
cd ParkingGarageSystem
dotnet run
```

### Sample Execution Walkthrough
The interactive console initializes with 5 slots (`S-01`, `S-02`, `M-01`, `M-02`, `L-01`) and supports testing all normal and edge-case flows:
1. **Check-In (`Option 1`):** Register a Motorcycle (`M-10` -> `S-01`), Car (`C-20` -> `M-01`), and Truck (`T-30` -> `L-01`).
2. **Duplicate Prevention (`Option 1`):** Re-entering `C-20` triggers `DuplicateVehicleException`.
3. **Capacity & Size Enforcement (`Option 1`):** Attempting to park a second Truck when only `Small` and `Medium` slots remain triggers `NoAvailableSlotException`.
4. **Check-Out & Ceiling Billing (`Option 2`):** Exiting `C-20` with a simulated duration of `2.2` hours bills 3 full hours (`60 EGP`) and immediately frees `M-01`.
