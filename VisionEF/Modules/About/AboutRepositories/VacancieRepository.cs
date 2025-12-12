using VisionEF.DAL;
using VisionEF.Modules.About.AboutInterfaces;
using VisionEF.Modules.About.AboutModels.VacanciesModels;
using Microsoft.EntityFrameworkCore;

namespace VisionEF.Modules.About.AboutRepositories
{
    internal class VacancieRepository : IVacancieRepository
    {
        private readonly VisionContext _context;

        public VacancieRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<Vacancie>> GetAllAsync()
        {
            return await _context.Vacancies.ToListAsync();
        }

        public async Task<Vacancie?> GetByIdAsync(Guid id)
        {
            return await _context.Vacancies.FirstOrDefaultAsync(v => v.Id == id);
        }

        public async Task AddAsync(Vacancie vacancie)
        {
            await _context.Vacancies.AddAsync(vacancie);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Vacancie vacancie)
        {
            _context.Vacancies.Update(vacancie);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var item = await _context.Vacancies.FirstOrDefaultAsync(v => v.Id == id);
            if (item != null)
            {
                _context.Vacancies.Remove(item);
                await _context.SaveChangesAsync();
            }
        }
    }
}

