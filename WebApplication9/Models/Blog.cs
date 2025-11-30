using System.ComponentModel.DataAnnotations;

namespace WebApplication9.Models
{
    public class Blog
    {
        public int Id { get; set; }

        [Required, MaxLength(150)]
        public string Title { get; set; }

        [Required]
        public string ImageUrl { get; set; }

        [Required, MaxLength(100)]
        public string Author { get; set; }

        [Required]
        public string Description { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
    }

    public class BlogDto
    {
        
        [Required, MaxLength(150)]
        public string Title { get; set; }

        [Required]
        public string ImageUrl { get; set; }

        [Required, MaxLength(100)]
        public string Author { get; set; }

        [Required]
        public string Description { get; set; }

        public DateTime Date { get; set; } = DateTime.Now;
    }
}
