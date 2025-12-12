using Microsoft.EntityFrameworkCore;
using System;
using VisionEF.DAL;
using VisionEF.Modules.Contact.ContactInterfaces;
using VisionEF.Modules.Contact.ContactModels;

namespace VisionEF.Modules.Contact.ContactRepositories
{
    internal class ContactInfoRepository : IContactInfoRepository
    {
        private readonly VisionContext _context;

        public ContactInfoRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<ContactInfo>> GetAllAsync()
        {
            return await _context.ContactInfos
                .Include(x => x.SocialMedias)
                .ToListAsync();
        }

        public async Task<ContactInfo?> GetByIdAsync(Guid id)
        {
            return await _context.ContactInfos
                .Include(x => x.SocialMedias)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(ContactInfo contactInfo)
        {
            await _context.ContactInfos.AddAsync(contactInfo);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(ContactInfo contactInfo)
        {
            _context.ContactInfos.Update(contactInfo);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var data = await _context.ContactInfos
                .Include(x => x.SocialMedias)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (data != null)
            {
                _context.ContactInfos.Remove(data);
                await _context.SaveChangesAsync();
            }
        }
    }
}
