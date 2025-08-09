using Nop.Plugin.ABGSistem.Domain.Entities;
namespace Nop.Plugin.ABGSistem.Services
{
    public interface ITagService
    {
        Task<VehicleTag?> GetByTokenAsync(string token);
        Task ClaimAsync(VehicleTag tag, int customerId);
        Task UpdateLastScanAsync(VehicleTag tag);
    }
}