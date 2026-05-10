using Microsoft.AspNetCore.Mvc;
using Domain.DTOs;
using Domain.Enums;
using Requests;
using Services;

namespace Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ExitController : ControllerBase
    {
        private readonly TicketService _ticketService;
        private readonly PricingService _pricingService;
        private readonly PaymentService _paymentService;
        private readonly SlotService _slotService;
        private readonly ReceiptService _receiptService;
        private readonly PaymentGatewayType _gatewayType;

        public ExitController(
            TicketService ticketService,
            PricingService pricingService,
            PaymentService paymentService,
            SlotService slotService,
            ReceiptService receiptService,
            PaymentGatewayType gatewayType)
        {
            _ticketService = ticketService;
            _pricingService = pricingService;
            _paymentService = paymentService;
            _slotService = slotService;
            _receiptService = receiptService;
            _gatewayType = gatewayType;
        }

        [HttpPost]
        public ActionResult<ExitResult> ExitVehicle([FromBody] ExitRequest request)
        {
            var ticket = _ticketService.GetTicket(request.TicketId);
            if (ticket == null)
                return NotFound(ExitResult.Failure("Ticket not found"));

            if (!ticket.IsActive)
                return BadRequest(ExitResult.Failure("Ticket is already inactive"));

            var fee = _pricingService.CalculateFee(
                ticket.VehicleType,
                ticket.EntryTime,
                DateTime.UtcNow);

            var payment = _paymentService.ProcessPayment(request.TicketId, fee, _gatewayType);

            if (payment.Status != PaymentStatus.Success)
                return BadRequest(ExitResult.Failure("Payment failed"));

            _slotService.ReleaseSlot(ticket.SlotId);

            var receipt = _receiptService.GenerateReceipt(request.TicketId, fee, payment.Status);

            return Ok(ExitResult.Ok(receipt, $"Payment successful. Total fee: ${fee:F2}"));
        }
    }
}