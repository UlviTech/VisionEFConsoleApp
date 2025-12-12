using System;
using System.Collections.Generic;
using System.Text;
namespace VisionEF.Modules.Contact.ContactModels
{
    internal class ContactInfo
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string MobileNumber { get; set; }
        public string Email { get; set; }
        public string Address { get; set; }
        public List<SocialMedia> SocialMedias { get; set; } = new();
    }
}
