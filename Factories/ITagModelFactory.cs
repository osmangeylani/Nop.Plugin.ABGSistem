namespace Nop.Plugin.ABGSistem.Factories
{
    using System.Threading.Tasks;
    using Nop.Plugin.ABGSistem.Domain.Entities;
    using Nop.Plugin.ABGSistem.Models.ViewModels.Tag;
    public interface ITagModelFactory
    {
        Task<VehicleTagModel> PrepareVehicleTagModelAsync(VehicleTag entity);
    }
}