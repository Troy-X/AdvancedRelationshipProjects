using AdvancedRelationship.Data;
using AdvancedRelationship.Models.SchoolSystem;
using AdvancedRelationship.ViewModels.SchoolVM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvancedRelationship.Controllers.SchoolController
{
    public class StudentController : Controller
    {
        private readonly AppDbContext _context;
        public StudentController(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IActionResult> Index(int? departmentId)
        {
            var department = await _context.Departments.Select(d => new DepartmentListVM()
            {
                Id = d.Id,
                Name = d.Name,
                StudentCount = d.Student.Count()
            }).AsNoTracking().ToListAsync();


            var studentsQuery = _context.Students.AsQueryable();

            if (departmentId.HasValue)
            {
                studentsQuery = studentsQuery.Where(s => s.DepartmentId == departmentId.Value);
            }

            var students = await studentsQuery.Select(s => new StudentListVM()
            {
                Id =s.Id,
                FirstName = s.FirstName,
                LastName = s.LastName,
                DepartmentName = s.Department.Name
            }).AsNoTracking().ToListAsync();

            ViewData["Departments"] = department;

            ViewData["SelectedDepartmentId"] = departmentId;

            return View(students);
        }

        public async Task<IActionResult> Create()
        {
            var department = await _context.Departments.Select(d => new DepartmentListVM()
            {
                Id = d.Id,
                Name = d.Name,
                StudentCount = d.Student.Count()
            }).AsNoTracking().ToListAsync();
            ViewData["Departments"] = department;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(StudentCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                var department = await _context.Departments.Select(d => new DepartmentListVM()
                {
                    Id = d.Id,
                    Name = d.Name,
                    StudentCount = d.Student.Count()
                }).AsNoTracking().ToListAsync();
                ViewData["Departments"] = department;
                return View(model);
            }

            var student = new Student()
            {
                FirstName = model.FirstName,
                LastName = model.LastName,
                DepartmentId = model.DepartmentId,
            };

            await _context.AddAsync(student);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new {departmentId = model.DepartmentId});
        }

        public async Task<IActionResult> Edit(int id)
        {
            var department = await _context.Departments.Select(d => new DepartmentListVM()
            {
                Id = d.Id,
                Name = d.Name,
                StudentCount = d.Student.Count()
            }).AsNoTracking().ToListAsync();
            ViewData["Departments"] = department;

            var student = await _context.Students.FindAsync(id);
            if (student == null) return NotFound();

            var vm = new StudentEditVM()
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DepartmentId = student.DepartmentId,
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(StudentEditVM model)
        {
            if (!ModelState.IsValid)
            {
                var department = await _context.Departments.Select(d => new DepartmentListVM()
                {
                    Id = d.Id,
                    Name = d.Name,
                    StudentCount = d.Student.Count()
                }).AsNoTracking().ToListAsync();
                ViewData["Departments"] = department;
                return View(model);
            }

            var student = await _context.Students.FindAsync(model.Id);
            if (student == null) return NotFound();

            student.Id = model.Id;
            student.FirstName = model.FirstName;
            student.LastName = model.LastName;
            student.DepartmentId = model.DepartmentId;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { departmentId = model.DepartmentId});
        }

        public async Task<IActionResult> Details(int id)
        {
            var student = await _context.Students.Include(s => s.Department).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            var vm = new StudentDetailsVM()
            {
                Id =student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DepartmentName = student.Department.Name
            };

            return View(vm);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var student = await _context.Students.Include(s => s.Department).FirstOrDefaultAsync(s => s.Id == id);
            if (student == null) return NotFound();

            var vm = new StudentDetailsVM()
            {
                Id = student.Id,
                FirstName = student.FirstName,
                LastName = student.LastName,
                DepartmentName = student.Department.Name
            };

            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(StudentDetailsVM model)
        {
            var student = await _context.Students.Include(s => s.Department).FirstOrDefaultAsync(s => s.Id == model.Id);
            if (student == null) return NotFound();

            _context.Students.Remove(student);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index");
        }
    }
}
