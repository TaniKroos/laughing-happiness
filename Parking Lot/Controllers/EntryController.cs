using Microsoft.AspNetCore.Mvc;
using Domain.DTOs;
using Domain.Enums;
using Domain.Models;
using Requests;
using Services;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class EntryController : ControllerBase
    {
        private readonly SlotService _slotService;
        private readonly TicketService _ticketService;

        public EntryController(SlotService slotService, TicketService ticketService)
        {
            _slotService = slotService;
            _ticketService = ticketService;
        }

        [HttpPost]
        public ActionResult<EntryResult> EnterVehicle([FromBody] EntryRequest request)
        {
            var slot = _slotService.AllocateSlot(request.VehicleType);
            if (slot == null)
                return BadRequest(EntryResult.Failure("No available slots for this vehicle type"));

            var vehicle = new Vehicle(request.LicensePlate, request.VehicleType);
            var ticket = _ticketService.GenerateTicket(vehicle.Id, request.VehicleType, slot.SlotId);

            return Ok(EntryResult.Ok(ticket, $"Vehicle parked in slot {slot.SlotId}"));
        }
    }
}