# Step 1 Gather reqs



# Functionl Req:

Entry Flow:
- Arrive at gate
- generate ticket
- assign a slot based on vehicle type
- Mark slot occupied
- retuyrn Entry resut with succss/failure status

Exit Flow:
- User presents a ticket
- Calculate fee based on pricing (min of flat and hourly pricing)
- Process Payment thrugh payment Gateway
- Release slot and generate reciept
- Return exit result with success/failure status

Admin Configs:
- Add/edit/delete floors and slots
- Define ricing rules base on vehicle type (bth flat an hourly steps)
- Update flat and hourly pricing vehicle types
- View current parking status

// you can think of cases like server failure 
// A human to override instead of automated gates


# Non Functinal Req
- Scalability
- Consstency
- Availability
- Latency
- Extensibility
- Security

# EdGE Cases
- Payment failure durng exit
- Ticket lost
- Clock skew
- slot state mismatch



# Step 2 :Identiyfy core entities

1. Vehicle
    id (UUD) PK
    LicensePlate: string
    vehicleType: Enum

2. Parking Slot
    id: (UUID) PK
    slotType: enum
    isOccupied: bool
    floorNumber: int

3. Floor
    id: (UUID) PK
    floorNumber:int
    slots: List<Parking Slots>

4. Ticket
    id: UUI PK
    vehicleId: UUID (FK -> vehicle.id)
    slotId: UUID (FK -> slot.id)
    entryTime: Timestamp
    isActive: bool

5. Reciept
    id: UUID PK
    ticketId: UUID (FK-> ticket.id)
    exitTime: timestamp
    totalFee: Double
    paymentStatus: Enum

6. PrcingRule
    id: UUID pk
    vehicleType: enum
    ratePerHour: Double
    flatRate: Double
    ruleType: Enum

7. Payment
    id: uuid PK
    ticketI: uuid (FK)
    amoount: Double
    gateWay: Enum
    status: enum

DOTs

8. EntryResult
    success: bool
    ticket: Ticket
    message: string

9. Exit Result
    success: bool
    reciept: Reciept
    message: string


# Step 3: Discuss Interaction Flow

1. Entry Flow
-> Drver enter, gets a slot, gets a ticket

2.  Exit flow
-> Driver exits, shows ticket, prices compute, pays amount, gets reciept, slot released, ticket deactivate

3. Admin flow
Amin reqs to add floor, add slots, or update pricing


# Step 4 - discuss class structure and relationships

note: Do not add classes to one package 
Follow architecture layer:

Client -> Controller -> Service Layer -> Repository Layer -> Domain layer


Controllers: 
1. EntryController
- EntryResult entryVehicle(String licensePlate, VehicleType vehicleType)

2. ExitController
- ExitResult exitvehicle(UUID ticketId)

3. Admin Controller
- void addFloor
- void addSlot
- void updatePricing


Services:
1. TicketService
- Ticket generateTicket
- Ticket getTicket

2. slotService
- ParkingSlot alocateSlot
- void releaseSlot

3. Pricing servce
- double calculatePrice

4. Payment Service
- bool processPayment

5. RecieptService
- Reciept generateReciept

6. Admin Service 
- void addFloor
- void addSlot
- void updatePricing


RepositoryLayer:
1. TicketRepo
- save
- Ticket findById
- List<Ticket> fndActveTickets()
- deactivateTicket

2. SlotRepo
- save
- ParkingSlot findById
- parkingSlot findAvialabeSlot

3. FloorRepo
- save
- Floor findByFloorNumber

4. PricingRuleRepo
- save
- PricingRule findByVehicleType

5. PaymentRepo
- save
- Payment findByTicketId


Interfaces:
1. PaymentGateWayAdapter

Implementations:
1. RazorPayAdapter
2. StripeAdapter


# Step 5: Core use case and methods

1. Entry Use Case
EnterVehicle() -> SlotService.allocateSlot() -> TicketService.GenerateTicket -> TicketReposioty.save() -> return EntryResult


2. Exit Use Case

exitVehicle() -> TicketService.getTicket() -> PricingService.calculateFee() -> PaymentService.processPayment() -> PaymentGateWayAdapter.pay() -> slotService.releaseSlot() -> RecieptService.generateRecept() -> return exitResult

3. Admin Use Case
addFloor -> AdminService.addFloor() -> FloorRepo.save()



# Step 6 : OOP principle & Design principles

Design Patterns used
1. Adapter Pattern - to integrate with diff paymentGateways
2. Repo patter - for data access
3. Service Layer Pattern - for business logic separation

OOP
1. Interface Segregatin
2. Dependency Inversion
3. Single Responsibility
4. Open/closed
5. Encapsulatin

# Step 7
Edge Cases
1. Exit w/o ticket - special admin endpints for manual operations
2. PaymentFailed - 
3. VehicleType mismatch
4. Time mismatch
5. Slot inconsistency

# Step 8 Class Diagrams and Package structures
1. Association -> I work with you
2. Aggregatin -> I have u but u are not mine
3. Composition -> You are mine and only mine 