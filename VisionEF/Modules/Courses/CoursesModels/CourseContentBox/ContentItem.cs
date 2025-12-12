using System;
using System.Collections.Generic;
using System.Text;

namespace VisionEF.Modules.Courses.CoursesModels.CourseContentBox
{
    internal class ContentItem
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public string Title { get; set; }
        public string Description { get; set; }
        public Guid CourseContentId { get; set; }
        public CourseContent CourseContent { get; set; }
    }
}
