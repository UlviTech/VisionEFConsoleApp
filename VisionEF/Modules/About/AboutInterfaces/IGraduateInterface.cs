

using VisionEF.Modules.About.AboutModels.GraduatesModels;

namespace VisionEF.Modules.About.AboutInterfaces
{
    internal interface IGraduateInterface
    {
        Task<List<Graduate>> GetAllAsync();
        Task<Graduate?> GetByIdAsync(Guid id);
        Task AddAsync(Graduate graduate);
        Task UpdateAsync(Graduate graduate);
        Task DeleteAsync(Guid id);
    }
}
