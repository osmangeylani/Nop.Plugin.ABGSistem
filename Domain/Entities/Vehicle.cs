using Nop.Core;
namespace Nop.Plugin.ABGSistem.Domain.Entities;
public class Vehicle : BaseEntity
{
    public int CustomerId { get; set; }
    public string PlateNumber { get; set; } = null!;
    public string? VIN { get; set; }
    public string Brand { get; set; } = null!;
    public string Model { get; set; } = null!;
    public int? ModelYear { get; set; }
    public string? EngineType { get; set; }
    public string? FuelType { get; set; }
    public string? Transmission { get; set; }
    public string? Color { get; set; }
    public DateTime? FirstRegistrationDate { get; set; }
    public int? OdometerKm { get; set; }
    public DateTime? OdometerUpdatedOnUtc { get; set; }
    public DateTime? InsuranceExpiryDate { get; set; }
    public DateTime? InspectionExpiryDate { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
}