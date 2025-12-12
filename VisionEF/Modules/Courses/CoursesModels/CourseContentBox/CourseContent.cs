using System;
using System.Collections.Generic;
using System.Text;
using VisionEF.Modules.Blogs.BlogModels;

namespace VisionEF.Modules.Courses.CoursesModels.CourseContentBox
{
    internal class CourseContent
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Paragraph { get; set; }
        public List<ContentItem> Items { get; set; } = new();
        public Guid CourseId { get; set; }
        public Course Course { get; set; }
    }
}
