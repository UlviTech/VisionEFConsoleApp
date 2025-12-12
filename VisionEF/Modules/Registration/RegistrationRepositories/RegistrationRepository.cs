using Microsoft.EntityFrameworkCore; 
using VisionEF.DAL;
using VisionEF.Modules.Registration.RegistrationInterfaces;
using VisionEF.Modules.Registration.RegistrationModels;

namespace VisionEF.Modules.Registration.RegistrationRepositories
{
    internal class RegistrationRepository : IRegistrationRepository
    {
        private readonly VisionContext _context;

        public RegistrationRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<Registrant>> GetAllAsync()
        {
            return await _context.Registrants.ToListAsync();
        }

        public async Task<Registrant?> GetByIdAsync(Guid id)
        {
            return await _context.Registrants.FirstOrDefaultAsync(r => r.Id == id);
        }

        public async Task AddAsync(Registrant registrant)
        {
            _context.Registrants.Add(registrant);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Registrant registrant)
        {
            _context.Registrants.Update(registrant);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var registrant = await _context.Registrants.FindAsync(id);
            if (registrant != null)
            {
                _context.Registrants.Remove(registrant);
                await _context.SaveChangesAsync();
            }
        }
    }
}
