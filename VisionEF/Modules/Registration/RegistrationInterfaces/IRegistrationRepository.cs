using VisionEF.Modules.Registration.RegistrationModels;

namespace VisionEF.Modules.Registration.RegistrationInterfaces
{
    internal interface IRegistrationRepository
    {
        Task<List<Registrant>> GetAllAsync();
        Task<Registrant?> GetByIdAsync(Guid id);
        Task AddAsync(Registrant registrant);
        Task UpdateAsync(Registrant registrant);
        Task DeleteAsync(Guid id);
    }
}
