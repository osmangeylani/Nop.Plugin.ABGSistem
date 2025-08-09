using Nop.Core;
namespace Nop.Plugin.ABGSistem.Domain.Entities;
public class ServicePersonnel : BaseEntity
{
    public int CustomerId { get; set; }
    public int ServiceCenterId { get; set; }
    public bool IsActive { get; set; } = true;
    public string? DisplayName { get; set; }
    public string? Phone { get; set; }
    public DateTime CreatedOnUtc { get; set; }
}