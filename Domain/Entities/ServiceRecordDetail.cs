using Nop.Core;
namespace Nop.Plugin.ABGSistem.Domain.Entities;
public class ServiceRecordDetail : BaseEntity
{
    public int ServiceRecordId { get; set; }
    public string Key { get; set; } = null!;
    public string? Value { get; set; }
    public string? DataType { get; set; }
    public string? Unit { get; set; }
    public int SortOrder { get; set; }
}