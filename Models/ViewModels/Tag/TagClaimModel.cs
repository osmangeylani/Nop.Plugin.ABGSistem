namespace Nop.Plugin.ABGSistem.Models.ViewModels.Tag
{
    using Nop.Web.Framework.Models;

    public class TagClaimModel
    {
        public string Token { get; set; } = "";
        public bool Success { get; set; }
        public string? Message { get; set; }
        // Eksik olan özellik (Controller ve View bunun üzerinden etiket bilgilerini gösteriyor)
        public VehicleTagModel? Tag { get; set; }
    }
}