using Nop.Core;
using Nop.Plugin.ABGSistem.Domain.Enums;
namespace Nop.Plugin.ABGSistem.Domain.Entities;
public class VehicleReminder : BaseEntity
{
    public int VehicleId { get; set; }
    public int CustomerId { get; set; }
    public string Title { get; set; } = null!;
    public string? Description { get; set; }
    public ReminderType ReminderType { get; set; }
    public DateTime? DueDateUtc { get; set; }
    public int? DueOdometerKm { get; set; }
    public int? LeadTimeDays { get; set; }
    public bool IsActive { get; set; } = true;
    public DateTime CreatedOnUtc { get; set; }
    public DateTime UpdatedOnUtc { get; set; }
    public DateTime? LastNotificationOnUtc { get; set; }
}