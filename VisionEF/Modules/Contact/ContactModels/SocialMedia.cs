using System;
using System.Collections.Generic;
using System.Text;

namespace VisionEF.Modules.Contact.ContactModels
{
    internal class SocialMedia
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Name { get; set; }
        public string Link { get; set; }
    }
}
