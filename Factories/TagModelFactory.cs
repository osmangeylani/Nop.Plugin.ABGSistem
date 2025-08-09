using System;
using System.Threading.Tasks;
using Nop.Plugin.ABGSistem.Domain.Entities;
using Nop.Plugin.ABGSistem.Domain.Enums;
using Nop.Plugin.ABGSistem.Models.ViewModels.Tag;
using Nop.Services.Localization;

namespace Nop.Plugin.ABGSistem.Factories
{
    public class TagModelFactory : ITagModelFactory
    {
        private readonly ILocalizationService _localizationService;
        public TagModelFactory(ILocalizationService localizationService)
        {
            _localizationService = localizationService;
        }

        public async Task<VehicleTagModel> PrepareVehicleTagModelAsync(VehicleTag entity)
        {
            if (entity == null)
                throw new ArgumentNullException(nameof(entity));

            var model = new VehicleTagModel
            {
                Id = entity.Id,
                PublicToken = entity.PublicToken,
                Status = entity.Status.ToString(),
                CreatedOnUtc = entity.CreatedOnUtc,
                ActivatedOnUtc = entity.ActivatedOnUtc,
                LastScanOnUtc = entity.LastScanOnUtc,
                Notes = entity.Notes,
                ActivatedOnStr = entity.ActivatedOnUtc?.ToString("yyyy-MM-dd HH:mm") ?? "-"
            };

            model.StatusHumanized = await LocalizeStatus(entity.Status);
            return model;
        }

        private async Task<string> LocalizeStatus(TagStatus status)
        {
            var key = status switch
            {
                TagStatus.Pending => "Abg.Tag.Status.Pending",
                TagStatus.Active => "Abg.Tag.Status.Active",
                TagStatus.Disabled => "Abg.Tag.Status.Disabled",
                TagStatus.Transferred => "Abg.Tag.Status.Transferred",
                _ => null
            };

            if (key == null)
                return status.ToString();

            var res = await _localizationService.GetResourceAsync(key);
            return string.IsNullOrWhiteSpace(res) ? status.ToString() : res;
        }
    }

}