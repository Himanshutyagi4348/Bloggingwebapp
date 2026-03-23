using Bloggingwebapp.Models;
using Microsoft.EntityFrameworkCore;

namespace Bloggingwebapp.Data
{
    public class Appdbcontext :  DbContext
    {
        public Appdbcontext(DbContextOptions<Appdbcontext>options) : base(options) 
        {
        
        }
        public DbSet<Post> Posts { get; set; }

        public DbSet<Category> Categories { get; set; }

        public DbSet<Comment> Comments { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Technology", Description = "Posts related to technology." },
                new Category { Id = 2, Name = "Lifestyle", Description = "Posts related to lifestyle." },
                new Category { Id = 3, Name = "Health", Description = "Posts related to Health." }
                );

            modelBuilder.Entity<Post>().HasData(
                new Post { Id = 1, Title = "Introduction to ASP.NET Core", Content = "ASP.NET Core is a cross-platform, high-performance framework for building modern, cloud-based, Internet-connected applications.",Author="john doe" ,Featureimagepath="dummy.jpg" ,CategoryId = 1 , Created = new DateTime(2024, 1, 1) },
                new Post { Id = 2, Title = "10 Tips for a Healthy Lifestyle", Content = "Maintaining a healthy lifestyle is essential for overall well-being. Here are 10 tips to help you achieve that.",Author="john doe" ,Featureimagepath="dummy.jpg" ,CategoryId = 2, Created = new DateTime(2024, 1, 2) },
                new Post { Id = 3, Title = "The Benefits of Regular Exercise", Content = "Regular exercise has numerous benefits for both physical and mental health. Here are some of the key advantages.",Author="john doe" ,Featureimagepath="dummy.jpg" ,CategoryId = 3 , Created = new DateTime(2024, 1, 3) }
                );
               
        }

    }
}
