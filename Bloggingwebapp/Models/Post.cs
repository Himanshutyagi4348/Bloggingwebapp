using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bloggingwebapp.Models
{
    public class Post
    {
       

        [Key]
        [Required(ErrorMessage = "Id is required.")]
        public int Id { get; set; }

        [Required(ErrorMessage = "Title is required.")]
        [MaxLength(400,ErrorMessage ="Title cannot exceed 400 characher")]
        public string Title { get; set; }

        [Required(ErrorMessage = "Content is required.")]
        public string Content { get; set; }

        [Required(ErrorMessage = "Author is required.")]
        [MaxLength(100, ErrorMessage = "Title cannot exceed 100 characher")]
        public string Author { get; set; }

        public string Featureimagepath { get; set; }

        [DataType(DataType.Date)]
        public DateTime Created { get; set; }=DateTime.Now;

        [ForeignKey("Category")]
        public int CategoryId { get; set; }

        public Category Category { get; set; }

        public ICollection<Comment> Comments { get; set; }

    }
}
