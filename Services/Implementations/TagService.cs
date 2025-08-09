using Nop.Data;
using Nop.Plugin.ABGSistem.Domain.Entities;
using Nop.Plugin.ABGSistem.Domain.Enums; // TagStatus enum’u burada ise
namespace Nop.Plugin.ABGSistem.Services.Implementations
{
    public class TagService : ITagService
    {
        private readonly IRepository<VehicleTag> _tagRepo;

        public TagService(IRepository<VehicleTag> tagRepo)
        {
            _tagRepo = tagRepo;
        }

        public async Task<VehicleTag?> GetByTokenAsync(string token)
        {
            if (string.IsNullOrWhiteSpace(token)) return null;
            return await _tagRepo.Table.FirstOrDefaultAsync(t => t.PublicToken == token);
        }

        public async Task ClaimAsync(VehicleTag tag, int customerId)
        {
            if (tag == null) throw new ArgumentNullException(nameof(tag));
            if (tag.CustomerId.HasValue)
                throw new InvalidOperationException("AlreadyClaimed");
            tag.CustomerId = customerId;
            tag.Status = TagStatus.Active;
            tag.ActivatedOnUtc = DateTime.UtcNow;
            await _tagRepo.UpdateAsync(tag);
        }

        public async Task UpdateLastScanAsync(VehicleTag tag)
        {
            tag.LastScanOnUtc = DateTime.UtcNow;
            await _tagRepo.UpdateAsync(tag);
        }
    }
}