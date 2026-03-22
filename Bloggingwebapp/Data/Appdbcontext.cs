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

    }
}
