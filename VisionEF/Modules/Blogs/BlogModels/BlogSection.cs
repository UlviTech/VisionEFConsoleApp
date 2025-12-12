using System;
using System.Collections.Generic;
using System.Text;

namespace VisionEF.Modules.Blogs.BlogModels
{
    internal class BlogSection
    {
        public int Id { get; set; }
        public string Subtitle { get; set; }
        public string Content { get; set; }
        public Guid BlogId { get; set; }
        public Blog Blog { get; set; }
    }
}
