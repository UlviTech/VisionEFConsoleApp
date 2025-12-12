using System;
using System.Collections.Generic;
using System.Text;
using VisionEF.Modules.Blogs.BlogModels;

namespace VisionEF.Modules.About.AboutModels.AboutUsModels
{
    internal class OurValues
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public List<string> Titles { get; set; } = new();
        public string Description { get; set; } 
    }
}
