using Microsoft.EntityFrameworkCore;
using System;
using VisionEF.DAL;
using VisionEF.Modules.About.AboutInterfaces;
using VisionEF.Modules.About.AboutModels.AboutUsModels;

namespace VisionEF.Modules.About.AboutRepositories
{
    internal class OurVisionRepository : IOurVisionRepository
    {
        private readonly VisionContext _context;

        public OurVisionRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<OurVision>> GetAllAsync()
        {
            return await _context.OurVisions.ToListAsync();
        }

        public async Task<OurVision?> GetByIdAsync(Guid id)
        {
            return await _context.OurVisions.FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task AddAsync(OurVision vision)
        {
            await _context.OurVisions.AddAsync(vision);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(OurVision vision)
        {
            _context.OurVisions.Update(vision);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var vision = await _context.OurVisions.FirstOrDefaultAsync(v => v.Id == id);

            if (vision != null)
            {
                _context.OurVisions.Remove(vision);
                await _context.SaveChangesAsync();
            }
        }
    }
}
