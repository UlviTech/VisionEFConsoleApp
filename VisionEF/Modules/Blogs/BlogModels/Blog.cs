using System;
using System.Collections.Generic;
using System.Text;
namespace VisionEF.Modules.Blogs.BlogModels
{
    internal class Blog
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string ImagePath { get; set; }
        public List<BlogSection> Sections { get; set; } = new();
    }
}
