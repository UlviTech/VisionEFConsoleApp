using Microsoft.EntityFrameworkCore;
using System;
using VisionEF.DAL;
using VisionEF.Modules.Courses.CoursesInterfaces;
using VisionEF.Modules.Courses.CoursesModels;

namespace VisionEF.Modules.Courses.CoursesRepositories
{
    internal class CourseRepository : ICourseRepository
    {
        private readonly VisionContext _context;

        public CourseRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<Course>> GetAllAsync()
        {
            return await _context.Courses
                .Include(c => c.Content)
                .ThenInclude(content => content.Items)
                .ToListAsync();
        }

        public async Task<Course?> GetByIdAsync(Guid id)
        {
            return await _context.Courses
                .Include(c => c.Content)
                .ThenInclude(content => content.Items)
                .FirstOrDefaultAsync(x => x.Id == id);
        }

        public async Task AddAsync(Course course)
        {
            await _context.Courses.AddAsync(course);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Course course)
        {
            _context.Courses.Update(course);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var course = await _context.Courses
                .Include(c => c.Content)
                .ThenInclude(content => content.Items)
                .FirstOrDefaultAsync(x => x.Id == id);

            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
        }
    }
}
