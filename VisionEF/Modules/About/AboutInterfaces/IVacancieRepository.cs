using System;
using System.Collections.Generic;
using System.Text;
using VisionEF.Modules.About.AboutModels.VacanciesModels;

namespace VisionEF.Modules.About.AboutInterfaces
{
    internal interface IVacancieRepository
    {
        Task<List<Vacancie>> GetAllAsync();
        Task<Vacancie?> GetByIdAsync(Guid id);
        Task AddAsync(Vacancie vacancie);
        Task UpdateAsync(Vacancie vacancie);
        Task DeleteAsync(Guid id);
    }
}
