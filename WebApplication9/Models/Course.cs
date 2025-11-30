using System.ComponentModel.DataAnnotations;

namespace WebApplication9.Models
{
    public class Course
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public string TrainerName { get; set; }
        public string TrainerImage { get; set; }
        public string IconImage { get; set; }
        public string Description { get; set; }
        public string Day { get; set; }
        public string Time { get; set; }
        public ICollection<CourseDetail> CourseDetails { get; set; }
    }

    public class CourseDto
    {
        public int? Id { get; set; }
        [Required]
        public string Title { get; set; }
        [Required]
        public string TrainerName { get; set; }
        [Required]
        public string TrainerImage { get; set; }
        [Required]
        public string IconImage { get; set; }
        [Required]
        public string Description { get; set; }
        [Required]
        public string Day { get; set; }
        [Required]
        public string Time { get; set; }
    }

    public class CourseDetail
    {
        public int Id { get; set; }

        public string Title { get; set; }          // اسم التمرين مثلاً
        public string Image { get; set; }          // صورة التمرين
        public string Description { get; set; }    // شرح التمرين أو الخطوة
        public string Trainer { get; set; }        // اسم المدرب أو الشخص اللي بيشرح
        public DateTime Date { get; set; }         // تاريخ النشر لو حبيت

        // العلاقة
        public int CourseId { get; set; }
        public Course Course { get; set; }
    }

    public class CourseDetailDto
    {
        public int? Id { get; set; }
        [Required]
        public string Title { get; set; }          // اسم التمرين مثلاً
        [Required]
        public string Image { get; set; }          // صورة التمرين
        [Required]
        public string Description { get; set; }    // شرح التمرين أو الخطوة
        [Required]
        public string Trainer { get; set; }        // اسم المدرب أو الشخص اللي بيشرح
        [Required]
        public DateTime Date { get; set; }         // تاريخ النشر لو حبيت
        [Required]
        // العلاقة
        public int CourseId { get; set; }
    }
}
