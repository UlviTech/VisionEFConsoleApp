using VisionEF.Modules.Courses.CoursesEnums;
using VisionEF.Modules.Courses.CoursesModels.CourseContentBox;

namespace VisionEF.Modules.Courses.CoursesModels
{
    internal class Course
    {
        public Guid Id { get; set; } = Guid.NewGuid();
        public CourseType CourseType { get; set; }
        public string MainDescription { get; set; }
        public string SubDescription { get; set; }
        public string VideoPath { get; set; }
        public string ImagePath { get; set; }
        public CourseContent Content { get; set; }    
    }
}
