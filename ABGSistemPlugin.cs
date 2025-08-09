using System.Collections.Generic;
using System.Threading.Tasks;
using Nop.Core;
using Nop.Services.Localization;
using Nop.Services.Plugins;
using Nop.Data.Migrations;

namespace Nop.Plugin.ABGSistem
{
    public class ABGSistemPlugin : BasePlugin
    {
        private readonly ILocalizationService _localizationService;
        private readonly IMigrationManager _migrationManager;
        private readonly IWebHelper _webHelper;
        public ABGSistemPlugin(
    ILocalizationService localizationService,
    IMigrationManager migrationManager,
    IWebHelper webHelper)
        {
            _localizationService = localizationService;
            _migrationManager = migrationManager;
            _webHelper = webHelper;
        }

        public override string GetConfigurationPageUrl()
            => $"{_webHelper.GetStoreLocation()}Admin/ABGTagAdmin/Configure"; // Henüz controller yoksa ileride eklersin veya boş bırakabilirsin.

        public override Task InstallAsync()
        {
            // 1) Migration (SENKRON çağrı)
            _migrationManager.ApplyUpMigrations(GetType().Assembly, MigrationProcessType.Installation);

            // 2) Lokalizasyon kaynakları
            var resources = new Dictionary<string, string>
            {
                ["Abg.Tag.NotFound"] = "Etiket bulunamadı.",
                ["Abg.Tag.InvalidRequest"] = "Geçersiz istek.",
                ["Abg.Tag.Claim.Success"] = "Etiket başarıyla sahiplenildi.",
                ["Abg.Tag.AlreadyClaimed"] = "Etiket zaten başka bir kullanıcıya ait.",
                ["Abg.Tag.Owned"] = "Bu etikete zaten sahipsiniz.",
                ["Abg.Tag.Status.Pending"] = "Beklemede",
                ["Abg.Tag.Status.Active"] = "Aktif",
                ["Abg.Tag.Status.Disabled"] = "Pasif",
                ["Abg.Tag.Status.Transferred"] = "Transfer Edildi"
            };

            // AddOrUpdateLocaleResourceAsync async olduğu için await etmek gerekir; InstallAsync Task döndürüyor
            return InstallInternalAsync(resources);
        }

        private async Task InstallInternalAsync(Dictionary<string, string> resources)
        {
            await _localizationService.AddOrUpdateLocaleResourceAsync(resources);
            await base.InstallAsync();
        }

        public override Task UninstallAsync()
        {
            return UninstallInternalAsync();
        }

        private async Task UninstallInternalAsync()
        {
            await _localizationService.DeleteLocaleResourcesAsync("Abg.Tag.");

            // Eğer uninstall’da tabloyu da kaldırmak istiyorsan:
            // _migrationManager.ApplyDownMigrations(GetType().Assembly);

            await base.UninstallAsync();
        }
    }

}