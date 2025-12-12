using VisionEF.DAL;
using VisionEF.Modules.About.AboutInterfaces;
using VisionEF.Modules.About.AboutModels.OurTeamModels;
using Microsoft.EntityFrameworkCore;

namespace VisionEF.Modules.About.AboutRepositories
{
    internal class TeamRepository : ITeamRepository
    {
        private readonly VisionContext _context;

        public TeamRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<TeamMember>> GetAllAsync()
        {
            return await _context.TeamMembers.ToListAsync();
        }

        public async Task<TeamMember?> GetByIdAsync(Guid id)
        {
            return await _context.TeamMembers.FirstOrDefaultAsync(t => t.Id == id);
        }

        public async Task AddAsync(TeamMember member)
        {
            await _context.TeamMembers.AddAsync(member);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(TeamMember member)
        {
            _context.TeamMembers.Update(member);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var member = await _context.TeamMembers.FirstOrDefaultAsync(t => t.Id == id);

            if (member != null)
            {
                _context.TeamMembers.Remove(member);
                await _context.SaveChangesAsync();
            }
        }
    }
}
