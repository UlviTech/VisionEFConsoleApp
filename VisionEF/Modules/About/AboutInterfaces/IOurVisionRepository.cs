
using VisionEF.Modules.About.AboutModels.AboutUsModels;

namespace VisionEF.Modules.About.AboutInterfaces
{
    internal interface IOurVisionRepository
    {
        Task<List<OurVision>> GetAllAsync();
        Task<OurVision?> GetByIdAsync(Guid id);
        Task AddAsync(OurVision vision);
        Task UpdateAsync(OurVision vision);
        Task DeleteAsync(Guid id);
    }
}
