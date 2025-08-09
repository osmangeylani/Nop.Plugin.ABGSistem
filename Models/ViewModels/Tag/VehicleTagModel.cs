namespace Nop.Plugin.ABGSistem.Models.ViewModels.Tag
{
    using System;
    using Nop.Web.Framework.Models;

    public class VehicleTagModel
    {
        public int Id { get; set; }
        public string PublicToken { get; set; } = "";
        public string Status { get; set; } = "";
        public string StatusHumanized { get; set; } = "";
        public DateTime CreatedOnUtc { get; set; }
        public DateTime? ActivatedOnUtc { get; set; }
        public DateTime? LastScanOnUtc { get; set; }
        public string? Notes { get; set; }
        public string ActivatedOnStr { get; set; } = "";
        // İstersen ileride Title vb. ekleyebilirsin
        // public string? Title { get; set; }
    }
}