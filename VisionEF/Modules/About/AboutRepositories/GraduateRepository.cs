using Microsoft.EntityFrameworkCore;
using System;
using VisionEF.DAL;
using VisionEF.Modules.About.AboutInterfaces;
using VisionEF.Modules.About.AboutModels.GraduatesModels;


namespace VisionEF.Modules.About.AboutRepositories
{
    internal class GraduateRepository : IGraduateInterface
    {
        private readonly VisionContext _context;

        public GraduateRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<Graduate>> GetAllAsync()
        {
            return await _context.Graduates.ToListAsync();
        }

        public async Task<Graduate?> GetByIdAsync(Guid id)
        {
            return await _context.Graduates.FirstOrDefaultAsync(g => g.Id == id);
        }

        public async Task AddAsync(Graduate graduate)
        {
            await _context.Graduates.AddAsync(graduate);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Graduate graduate)
        {
            _context.Graduates.Update(graduate);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var item = await _context.Graduates.FirstOrDefaultAsync(g => g.Id == id);
            if (item != null)
            {
                _context.Graduates.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}
