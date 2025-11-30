using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using WebApplication9.Models;

namespace WebApplication9.Controllers
{
    public class CourseController : Controller
    {
        private readonly AppDbContext _context;

        public CourseController(AppDbContext context)
        {
            _context = context;
        }

        // Read: قائمة الكورسات
        public async Task<IActionResult> Index(int page = 1)
        {
            int pageSize = 6; // عدد الكورسات في الصفحة
            var totalCourses = await _context.Courses.CountAsync();
            var totalPages = (int)Math.Ceiling(totalCourses / (double)pageSize);

            var courses = await _context.Courses
                .OrderByDescending(c => c.Id)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();

            ViewBag.CurrentPage = page;
            ViewBag.TotalPages = totalPages;

            return View(courses);
        }


        public async Task<IActionResult> LoadMore(int skip)
        {
            var courses = await _context.Courses
                .OrderByDescending(c => c.Id)
                .Skip(skip)
                .Take(6)
                .ToListAsync();

            return PartialView("_CourseItemsPartial", courses);
        }

        // Create: GET
        public IActionResult Create()
        {
            return View();
        }

        // Create: POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(CourseDto course)
        {
            var newCourse = new Course
            {
                Title = course.Title,
                TrainerName = course.TrainerName,
                TrainerImage = course.TrainerImage,
                IconImage = course.IconImage,
                Description = course.Description,
                Day = course.Day,
                Time = course.Time
            };
            if (ModelState.IsValid)
            {
                _context.Courses.Add(newCourse);
                await _context.SaveChangesAsync();
                return RedirectToAction(nameof(Index));
            }
            return View(course);
        }

        // Update: GET
        public async Task<IActionResult> Edit(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            return View(course);
        }

        // Update: POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(int id, CourseDto course)
        {
            var existingCourse = await _context.Courses.FindAsync(id);
            if (existingCourse == null) return NotFound();

            existingCourse.Title = course.Title;
            existingCourse.TrainerName = course.TrainerName;
            existingCourse.TrainerImage = course.TrainerImage;
            existingCourse.IconImage = course.IconImage;
            existingCourse.Description = course.Description;
            existingCourse.Day = course.Day;
            existingCourse.Time = course.Time;

            await _context.SaveChangesAsync();
            return RedirectToAction(nameof(Index));

        }

        // Delete: GET
        public async Task<IActionResult> Delete(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course == null) return NotFound();
            return View(course);
        }

        // Delete: POST
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var course = await _context.Courses.FindAsync(id);
            if (course != null)
            {
                _context.Courses.Remove(course);
                await _context.SaveChangesAsync();
            }
            return RedirectToAction(nameof(Index));
        }

        // Details
        public async Task<IActionResult> Details(int id)
        {
            var course = await _context.Courses.Include(x=>x.CourseDetails).FirstOrDefaultAsync(c => c.Id == id);
            if (course == null) return NotFound();
            return View(course);
        }

        // GET: Create Course Detail
        [HttpGet]
        public IActionResult CreateDetail(int courseId)
        {
            var dto = new CourseDetailDto
            {
                CourseId = courseId,
                Date = DateTime.Now
            };
            return View(dto);
        }

        // POST: Create Course Detail
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CreateDetail(CourseDetailDto dto)
        {
            if (!ModelState.IsValid)
                return View(dto);

            var course = await _context.Courses.Include(c => c.CourseDetails)
                                               .FirstOrDefaultAsync(c => c.Id == dto.CourseId);

            if (course == null)
                return NotFound();

            var detail = new CourseDetail
            {
                Title = dto.Title,
                Image = dto.Image,
                Description = dto.Description,
                Trainer = dto.Trainer,
                Date = dto.Date,
                CourseId = dto.CourseId
            };

            _context.CourseDetails.Add(detail);
            await _context.SaveChangesAsync();

            return RedirectToAction(nameof(Details), new { id = dto.CourseId });
        }

    }
}
