using Nop.Core;
namespace Nop.Plugin.ABGSistem.Domain.Entities;
public class ServiceRecord : BaseEntity
{
    public int VehicleId { get; set; }
    public int ServiceCenterId { get; set; }
    public int? ServicePersonnelId { get; set; }
    public int? TagId { get; set; }
    public int? OdometerKm { get; set; }
    public string? Summary { get; set; }
    public decimal? TotalCost { get; set; }
    public string? CurrencyCode { get; set; }
    public DateTime PerformedOnUtc { get; set; }
    public bool IsLocked { get; set; }
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
}