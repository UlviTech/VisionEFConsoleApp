using Microsoft.EntityFrameworkCore;
using VisionEF.Modules.About.AboutModels.AboutUsModels;
using VisionEF.Modules.About.AboutModels.GraduatesModels;
using VisionEF.Modules.About.AboutModels.OurTeamModels;
using VisionEF.Modules.About.AboutModels.VacanciesModels;
using VisionEF.Modules.Blogs.BlogModels;
using VisionEF.Modules.Contact.ContactModels;
using VisionEF.Modules.Courses.CoursesModels;
using VisionEF.Modules.Courses.CoursesModels.CourseContentBox;
using VisionEF.Modules.Registration.RegistrationModels;

namespace VisionEF.DAL
{
    internal class VisionContext : DbContext
    {
        //Blog
        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogSection> BlogSections { get; set; }
        //Contact
        public DbSet<ContactInfo> ContactInfos { get; set; }
        public DbSet<SocialMedia> SocialMedias { get; set; }
        //Courses
        public DbSet<Course> Courses { get; set; }
        public DbSet<ContentItem> ContentItems { get; set; }
        public DbSet<CourseContent> CourseContents { get; set; }
        //Registrants
        public DbSet<Registrant> Registrants { get; set; }
        //Vacancies
        public DbSet<Vacancie> Vacancies { get; set; }
        //About Team Members
        public DbSet<TeamMember> TeamMembers { get; set; }
        //About Graduates
        public DbSet<Graduate> Graduates { get; set; }
        // About us
        public DbSet<OurVision> OurVisions { get; set; }
        public DbSet<OurValues> OurValues { get; set; }
        public DbSet<ChooseUs> ChooseUs { get; set; }
        public DbSet<ChooseItem> ChooseItems { get; set; }




        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer(
            "Server=ULVI\\SQLEXPRESS;Database=VisionDb;Trusted_Connection=True;TrustServerCertificate=True;");
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Blog>()
               .HasMany(b => b.Sections)
               .WithOne(s => s.Blog)
               .HasForeignKey(s => s.BlogId)
               .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Blog>()
                .Property(b => b.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<BlogSection>()
                .Property(s => s.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<Course>()
                .HasOne(c => c.Content)
                .WithOne(cc => cc.Course)
                .HasForeignKey<CourseContent>(cc => cc.CourseId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Course>()
                .Property(c => c.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<CourseContent>()
                .Property(cc => cc.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<CourseContent>()
                .HasMany(cc => cc.Items)
                .WithOne(ci => ci.CourseContent)
                .HasForeignKey(ci => ci.CourseContentId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<ContentItem>()
                .Property(ci => ci.Id)
                .ValueGeneratedOnAdd();

            modelBuilder.Entity<ContactInfo>()
               .Property(c => c.Id)
               .ValueGeneratedOnAdd();

            modelBuilder.Entity<ContactInfo>()
                .Ignore(c => c.SocialMedias);
        }


    }
}
