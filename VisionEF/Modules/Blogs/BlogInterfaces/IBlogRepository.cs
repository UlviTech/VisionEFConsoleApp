using System;
using System.Collections.Generic;
using System.Text;
using VisionEF.Modules.Blogs.BlogModels;

namespace VisionEF.Modules.Blogs.BlogInterfaces
{
    internal interface IBlogRepository
    {
        Task<List<Blog>> GetAllAsync();
        Task<Blog?> GetByIdAsync(Guid id);
        Task AddAsync(Blog blog);
        Task UpdateAsync(Blog blog);
        Task DeleteAsync(Guid id);
    }

}
