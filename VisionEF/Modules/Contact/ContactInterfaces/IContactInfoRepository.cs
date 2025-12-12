using System;
using System.Collections.Generic;
using System.Text;
using VisionEF.Modules.Contact.ContactModels;

namespace VisionEF.Modules.Contact.ContactInterfaces
{
    internal interface IContactInfoRepository
    {
        Task<List<ContactInfo>> GetAllAsync();
        Task<ContactInfo?> GetByIdAsync(Guid id);
        Task AddAsync(ContactInfo contactInfo);
        Task UpdateAsync(ContactInfo contactInfo);
        Task DeleteAsync(Guid id);
    }
}
