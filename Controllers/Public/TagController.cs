using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Nop.Web.Framework.Controllers;
using Nop.Services.Customers;
using Nop.Core;
using Nop.Services.Localization;
using Nop.Plugin.ABGSistem.Services;
using Nop.Plugin.ABGSistem.Factories;
// Aşağıdakilerden sadece doğru olanı bırak
using Nop.Plugin.ABGSistem.Models.ViewModels.Tag; // Eğer dosya yapın böyleyse
// using Nop.Plugin.ABGSistem.Models.Tag;        // Eğer Models/Tag klasöründeyse

namespace Nop.Plugin.ABGSistem.Controllers
{
    public class TagController : BasePluginController
    {
        private readonly ITagService _tagService;
        private readonly IWorkContext _workContext;
        private readonly ICustomerService _customerService;
        private readonly ILocalizationService _localization;
        private readonly ITagModelFactory _tagModelFactory;
        public TagController(
    ITagService tagService,
    IWorkContext workContext,
    ICustomerService customerService,
    ILocalizationService localization,
    ITagModelFactory tagModelFactory)
        {
            _tagService = tagService;
            _workContext = workContext;
            _customerService = customerService;
            _localization = localization;
            _tagModelFactory = tagModelFactory;
        }

        [HttpGet]
        public async Task<IActionResult> Landing(string token)
        {
            token = token?.Trim();

            if (string.IsNullOrWhiteSpace(token))
                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/TagNotFound.cshtml");

            var tag = await _tagService.GetByTokenAsync(token);
            if (tag == null)
                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/TagNotFound.cshtml");

            var customer = await _workContext.GetCurrentCustomerAsync();
            if (customer == null || await _customerService.IsGuestAsync(customer))
            {
                var returnUrl = Url.Action("Landing", "Tag", new { token });
                return RedirectToAction("Login", "Customer", new { returnUrl });
            }

            // Etiket zaten bu müşteriye ait
            if (tag.CustomerId == customer.Id)
            {
                var ownedModel = await _tagModelFactory.PrepareVehicleTagModelAsync(tag);
                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/TagOwned.cshtml", ownedModel);
            }

            // Başka müşteriye ait
            if (tag.CustomerId.HasValue && tag.CustomerId != customer.Id)
                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/TagAlreadyClaimed.cshtml");

            // Sahiplenilebilir durumda
            var claimModel = new TagClaimModel
            {
                Token = token,
                Success = false
            };
            return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/ClaimTag.cshtml", claimModel);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Claim(TagClaimModel model)
        {
            // Model null gelirse yeniden oluştur
            model ??= new TagClaimModel();

            model.Token = model.Token?.Trim();

            if (string.IsNullOrWhiteSpace(model.Token))
            {
                ModelState.AddModelError("", await SafeRes("Abg.Tag.InvalidRequest", "Geçersiz istek."));
                model.Success = false;
                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/ClaimTag.cshtml", model);
            }

            var tag = await _tagService.GetByTokenAsync(model.Token);
            if (tag == null)
            {
                model.Success = false;
                model.Message = await SafeRes("Abg.Tag.NotFound", "Etiket bulunamadı.");
                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/ClaimTag.cshtml", model);
            }

            var customer = await _workContext.GetCurrentCustomerAsync();
            if (customer == null || await _customerService.IsGuestAsync(customer))
            {
                var returnUrl = Url.Action("Landing", "Tag", new { token = model.Token });
                return RedirectToAction("Login", "Customer", new { returnUrl });
            }

            // Zaten birine ait
            if (tag.CustomerId.HasValue)
            {
                if (tag.CustomerId == customer.Id)
                {
                    // Kendi etiketi
                    var ownedModel = await _tagModelFactory.PrepareVehicleTagModelAsync(tag);
                    return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/TagOwned.cshtml", ownedModel);
                }

                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/TagAlreadyClaimed.cshtml");
            }

            try
            {
                await _tagService.ClaimAsync(tag, customer.Id);

                var tagModel = await _tagModelFactory.PrepareVehicleTagModelAsync(tag);

                model.Success = true;
                model.Message = await SafeRes("Abg.Tag.Claim.Success", "Etiket başarıyla sahiplenildi.");
                model.Tag = tagModel;

                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/ClaimSuccess.cshtml", model);
            }
            catch (Exception ex)
            {
                model.Success = false;
                // Prod ortamda ham mesaj yerine lokalize / genel hata mesajı göstermek daha güvenli
                model.Message = ex.Message;
                return View("~/Plugins/Nop.Plugin.ABGSistem/Views/Tag/ClaimTag.cshtml", model);
            }
        }

        private async Task<string> SafeRes(string key, string fallback)
        {
            try
            {
                var txt = await _localization.GetResourceAsync(key);
                return string.IsNullOrWhiteSpace(txt) ? fallback : txt;
            }
            catch
            {
                return fallback;
            }
        }
    }

}