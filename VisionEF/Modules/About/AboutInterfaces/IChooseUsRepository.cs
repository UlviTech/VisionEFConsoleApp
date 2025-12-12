using VisionEF.Modules.About.AboutModels.AboutUsModels;

namespace VisionEF.Modules.About.AboutInterfaces
{
    internal interface IChooseUsRepository
    {
        Task<List<ChooseUs>> GetAllAsync();
        Task<ChooseUs?> GetByIdAsync(Guid id);
        Task AddAsync(ChooseUs chooseUs);
        Task UpdateAsync(ChooseUs chooseUs);
        Task DeleteAsync(Guid id);
    }
}
