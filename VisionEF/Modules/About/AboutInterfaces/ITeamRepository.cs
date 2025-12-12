using Microsoft.EntityFrameworkCore;
using VisionEF.Modules.About.AboutModels.OurTeamModels;


namespace VisionEF.Modules.About.AboutInterfaces
{
    internal interface ITeamRepository
    {
        Task<List<TeamMember>> GetAllAsync();
        Task<TeamMember?> GetByIdAsync(Guid id);
        Task AddAsync(TeamMember member);
        Task UpdateAsync(TeamMember member);
        Task DeleteAsync(Guid id);
    }
}
