using Microsoft.AspNetCore.Mvc;
using Controllers;
using Domain.Enums;
using PaymentGateway;
using Repository.Implementations;
using Repository.Interfaces;
using Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

builder.Services.AddSingleton<ITicketRepo, InMemoryTicketRepo>();
builder.Services.AddSingleton<ISlotRepo, InMemorySlotRepo>();
builder.Services.AddSingleton<IFloorRepo, InMemoryFloorRepo>();
builder.Services.AddSingleton<IPricingRuleRepo, InMemoryPricingRuleRepo>();
builder.Services.AddSingleton<IPaymentRepo, InMemoryPaymentRepo>();

builder.Services.AddSingleton<IPaymentGatewayAdapter, RazorPayAdapter>();

builder.Services.AddScoped<SlotService>();
builder.Services.AddScoped<TicketService>();
builder.Services.AddScoped<PricingService>();
builder.Services.AddScoped<PaymentService>();
builder.Services.AddScoped<ReceiptService>();
builder.Services.AddScoped<AdminService>();

builder.Services.AddScoped<EntryController>();
builder.Services.AddScoped<ExitController>(sp => new ExitController(
    sp.GetRequiredService<TicketService>(),
    sp.GetRequiredService<PricingService>(),
    sp.GetRequiredService<PaymentService>(),
    sp.GetRequiredService<SlotService>(),
    sp.GetRequiredService<ReceiptService>(),
    PaymentGatewayType.RazorPay
));
builder.Services.AddScoped<AdminController>();

var app = builder.Build();

InitializeParkingLot(app.Services);

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

void InitializeParkingLot(IServiceProvider services)
{
    using var scope = services.CreateScope();
    var adminService = scope.ServiceProvider.GetRequiredService<AdminService>();

    adminService.AddFloor(1);
    adminService.AddFloor(2);

    adminService.AddSlot(1, SlotType.TwoWheeler);
    adminService.AddSlot(1, SlotType.TwoWheeler);
    adminService.AddSlot(1, SlotType.FourWheeler);
    adminService.AddSlot(1, SlotType.FourWheeler);
    adminService.AddSlot(1, SlotType.EV);
    adminService.AddSlot(2, SlotType.FourWheeler);
    adminService.AddSlot(2, SlotType.FourWheeler);
    adminService.AddSlot(2, SlotType.TwoWheeler);

    adminService.UpdatePricing(VehicleType.TwoWheeler, 10.0, 50.0);
    adminService.UpdatePricing(VehicleType.FourWheeler, 20.0, 100.0);
    adminService.UpdatePricing(VehicleType.EV, 25.0, 120.0);
}