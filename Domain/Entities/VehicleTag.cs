using Nop.Core;
using Nop.Plugin.ABGSistem.Domain.Enums;
namespace Nop.Plugin.ABGSistem.Domain.Entities;
public class VehicleTag : BaseEntity
{
    public string PublicToken { get; set; } = null!;
    public string? SecretHash { get; set; }
    public int? CustomerId { get; set; }
    public int? VehicleId { get; set; }
    public TagStatus Status { get; set; } = TagStatus.Pending;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime? ActivatedOnUtc { get; set; }
    public DateTime? LastScanOnUtc { get; set; }
    public string? Notes { get; set; }
}