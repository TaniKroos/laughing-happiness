using Microsoft.AspNetCore.Mvc;
using Domain.Enums;
using Domain.Models;
using Requests;
using Services;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AdminController : ControllerBase
    {
        private readonly AdminService _adminService;

        public AdminController(AdminService adminService)
        {
            _adminService = adminService;
        }

        [HttpPost("floor")]
        public ActionResult<Floor> AddFloor([FromBody] AddFloorRequest request)
        {
            try
            {
                var floor = _adminService.AddFloor(request.FloorNumber);
                return CreatedAtAction(nameof(GetParkingStatus), floor);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPost("slot")]
        public ActionResult<Slot> AddSlot([FromBody] AddSlotRequest request)
        {
            try
            {
                var slot = _adminService.AddSlot(request.FloorNumber, request.SlotType);
                return CreatedAtAction(nameof(GetParkingStatus), slot);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpPut("pricing")]
        public ActionResult UpdatePricing([FromBody] UpdatePricingRequest request)
        {
            _adminService.UpdatePricing(request.VehicleType, request.RatePerHour, request.FlatRate);
            return Ok(new { message = "Pricing updated successfully" });
        }

        [HttpGet("status")]
        public ActionResult<string> GetParkingStatus()
        {
            return Ok(_adminService.GetParkingStatus());
        }
    }
}