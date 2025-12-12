using VisionEF.Modules.About.AboutModels.AboutUsModels;

namespace VisionEF.Modules.About.AboutInterfaces
{
    internal interface IOurValuesRepository
    {
        Task<List<OurValues>> GetAllAsync();
        Task<OurValues?> GetByIdAsync(Guid id);
        Task AddAsync(OurValues values);
        Task UpdateAsync(OurValues values);
        Task DeleteAsync(Guid id);
    }
}
