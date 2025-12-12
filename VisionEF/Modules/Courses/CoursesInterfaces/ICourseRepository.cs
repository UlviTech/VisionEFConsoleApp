

using VisionEF.Modules.Courses.CoursesModels;

namespace VisionEF.Modules.Courses.CoursesInterfaces
{
    internal interface ICourseRepository
    {
        Task<List<Course>> GetAllAsync();
        Task<Course?> GetByIdAsync(Guid id);
        Task AddAsync(Course course);
        Task UpdateAsync(Course course);
        Task DeleteAsync(Guid id);
    }
}
