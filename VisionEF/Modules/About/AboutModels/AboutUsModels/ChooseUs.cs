using System;
using System.Collections.Generic;
using System.Text;
using VisionEF.Modules.Blogs.BlogModels;

namespace VisionEF.Modules.About.AboutModels.AboutUsModels
{
    internal class ChooseUs
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Titles { get; set; }
        public string Paragraph { get; set; }
        public List<ChooseItem> Items { get; set; } = new();
    }
}
