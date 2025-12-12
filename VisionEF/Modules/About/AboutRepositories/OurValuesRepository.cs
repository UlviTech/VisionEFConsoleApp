using Microsoft.EntityFrameworkCore;
using VisionEF.DAL;
using VisionEF.Modules.About.AboutInterfaces;
using VisionEF.Modules.About.AboutModels.AboutUsModels;

namespace VisionEF.Modules.About.AboutRepositories
{
    internal class OurValuesRepository : IOurValuesRepository
    {
        private readonly VisionContext _context;

        public OurValuesRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<OurValues>> GetAllAsync()
        {
            return await _context.OurValues.ToListAsync();
        }

        public async Task<OurValues?> GetByIdAsync(Guid id)
        {
            return await _context.OurValues.FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task AddAsync(OurValues values)
        {
            await _context.OurValues.AddAsync(values);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(OurValues values)
        {
            _context.OurValues.Update(values);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var values = await _context.OurValues.FirstOrDefaultAsync(v => v.Id == id);

            if (values != null)
            {
                _context.OurValues.Remove(values);
                await _context.SaveChangesAsync();
            }
        }
    }
}
