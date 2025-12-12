using Microsoft.EntityFrameworkCore;
using VisionEF.DAL;
using VisionEF.Modules.Blogs.BlogInterfaces;
using VisionEF.Modules.Blogs.BlogModels;


namespace VisionEF.Modules.Blogs.BlogRepositories
{
    internal class BlogRepository : IBlogRepository
    {
        private readonly VisionContext _context;

        public BlogRepository(VisionContext context)
        {
            _context = context;
        }

        public async Task<List<Blog>> GetAllAsync()
        {
            return await _context.Blogs
                .Include(b => b.Sections)
                .ToListAsync();
        }

        public async Task<Blog?> GetByIdAsync(Guid id)
        {
            return await _context.Blogs
                .Include(b => b.Sections)
                .FirstOrDefaultAsync(b => b.Id == id);
        }

        public async Task AddAsync(Blog blog)
        {
            _context.Blogs.Add(blog);
            await _context.SaveChangesAsync();
        }

        public async Task UpdateAsync(Blog blog)
        {
            _context.Blogs.Update(blog);
            await _context.SaveChangesAsync();
        }

        public async Task DeleteAsync(Guid id)
        {
            var blog = await _context.Blogs.FindAsync(id);
            if (blog != null)
            {
                _context.Blogs.Remove(blog);
                await _context.SaveChangesAsync();
            }
        }
    }
}
