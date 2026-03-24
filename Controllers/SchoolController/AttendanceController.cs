using AdvancedRelationship.Data;
using AdvancedRelationship.Models.SchoolSystem;
using AdvancedRelationship.ViewModels.SchoolVM;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AdvancedRelationship.Controllers.SchoolController
{
    public class AttendanceController : Controller
    {
        private readonly AppDbContext _context;
        public AttendanceController(AppDbContext context)
        {
            _context = context;
        }
        public async Task<IActionResult> Index(int studentId)
        {
            var attendance = await _context.Attendances.Where(a => a.StudentId == studentId).Select(a => new AttendanceListVM()
            {
                Id = a.Id,
                Date = a.Date,
                status = a.Status
            }).AsNoTracking().ToListAsync();
            ViewData["StudentId"] = studentId;


            return View(attendance);
        }

        public async Task<IActionResult> Create(int studentId)
        {
            var vm = new AttendanceCreateVM()
            {
                Date = DateTime.Now,
                StudentId = studentId                
            };
            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Create(AttendanceCreateVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var attendance = new Attendance()
            {
                Date = model.Date,
                Status = model.Status,
                StudentId = model.StudentId
            };
            await _context.AddAsync(attendance);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new { studentId = model.StudentId});
        }

        public async Task<IActionResult> Edit(int id)
        {
            var attendance = await _context.Attendances.FindAsync(id);
            if (attendance == null) return NotFound();

            var vm = new AttendanceEditVM()
            {
                Id = attendance.Id,
                Date = attendance.Date,
                Status = attendance.Status,
                StudentId = attendance.StudentId
            };

            return View(vm);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Edit(AttendanceEditVM model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }


            var attendance = await _context.Attendances.FindAsync(model.Id);
            if (attendance == null) return NotFound();

            attendance.Date = model.Date;
            attendance.Status = model.Status;
            attendance.StudentId = model.StudentId;

            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new {studentId = model.StudentId });
        }

        public async Task<IActionResult> Details(int id)
        {
            var attendance = await _context.Attendances.Include(a => a.Student).FirstOrDefaultAsync(a => a.Id == id);
            if (attendance == null) return NotFound();

            var vm = new AttendanceDetailsVM()
            {
                Id = attendance.Id,
                Date = attendance.Date,
                status = attendance.Status,
                StudentFirstName = attendance.Student.FirstName,
                StudentLastName = attendance.Student.LastName, 
                StudentId = attendance.StudentId
            };
            return View(vm);
        }

        public async Task<IActionResult> Delete(int id)
        {
            var attendance = await _context.Attendances.Include(a => a.Student).FirstOrDefaultAsync(a => a.Id == id);
            if (attendance == null) return NotFound();

            var vm = new AttendanceDetailsVM()
            {
                Id = attendance.Id,
                Date = attendance.Date,
                status = attendance.Status,
                StudentFirstName = attendance.Student.FirstName,
                StudentLastName = attendance.Student.LastName,
                StudentId = attendance.StudentId
            };
            return View(vm);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> DeleteConfirmed(AttendanceDetailsVM model)
        {
            var attendance = await _context.Attendances.Include(a => a.Student).FirstOrDefaultAsync(a => a.Id == model.Id);
            if (attendance == null) return NotFound();

            _context.Attendances.Remove(attendance);
            await _context.SaveChangesAsync();
            return RedirectToAction("Index", new {studentId = model.StudentId});
        }

    }
}
