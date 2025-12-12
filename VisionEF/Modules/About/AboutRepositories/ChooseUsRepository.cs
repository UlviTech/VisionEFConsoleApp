using Microsoft.EntityFrameworkCore;
using VisionEF.DAL;
using VisionEF.Modules.About.AboutInterfaces;
using VisionEF.Modules.About.AboutModels.AboutUsModels;

namespace VisionEF.Modules.About.AboutRepositories
{
    internal class ChooseUsRepository : IChooseUsRepository
    {
        private readonly VisionContext _context;

        public ChooseUsRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<ChooseUs>> GetAllAsync()
        {
            return await _context.ChooseUs
                .Include(c => c.Items)
                .ToListAsync();
        }

        public async Task<ChooseUs?> GetByIdAsync(Guid id)
        {
            return await _context.ChooseUs
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == id);
        }

        public async Task AddAsync(ChooseUs chooseUs)
        {
            await _context.ChooseUs.AddAsync(chooseUs);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ChooseUs chooseUs)
        {
            _context.ChooseUs.Update(chooseUs);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var chooseUs = await _context.ChooseUs
                .Include(c => c.Items)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (chooseUs != null)
            {
                _context.ChooseUs.Remove(chooseUs);
                await _context.SaveChangesAsync();
            }
        }
    }
}
