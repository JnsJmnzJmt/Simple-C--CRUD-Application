using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using CRUD_student.Data;
using CRUD_student.Models;
using CRUD_student.Models.Entities;

namespace CRUD_student.Controllers
{
    public class StudentsController : Controller
    {
        private readonly ApplicationDbContext dbContext;

        public StudentsController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        // Ito ang bubuksan kapag pumunta sa /Students/Add (GET)
        [HttpGet]
        public IActionResult Add()
        {
            return View();
        }

        // Ito ang tatakbo kapag pinindot ang "Add" button sa form (POST)
        [HttpPost]
        public async Task<IActionResult> Add(AddStudentViewModel viewModel)
        {
            var student = new Student()
            {
                StudentNo = viewModel.StudentNo,
                FirstName = viewModel.FirstName,
                LastName = viewModel.LastName,
                Sex = viewModel.Sex,
                Birthdate = viewModel.Birthdate,
                Course = viewModel.Course,
                YearLevel = viewModel.YearLevel,
                Section = viewModel.Section
            };

            await dbContext.Students.AddAsync(student);
            await dbContext.SaveChangesAsync();

            return RedirectToAction("List");
        }

        // Ito ang nagpapakita ng listahan ng lahat ng students
        [HttpGet]
        public async Task<IActionResult> List()
        {
            var students = await dbContext.Students.ToListAsync();
            return View(students);
        }

        // Ito ang bubuksan kapag pinindot ang "Edit" sa isang row (GET)
        [HttpGet]
        public async Task<IActionResult> Edit(int id)
        {
            var student = await dbContext.Students.FindAsync(id);

            if (student is not null)
            {
                var viewModel = new EditStudentViewModel()
                {
                    Id = student.Id,
                    StudentNo = student.StudentNo,
                    FirstName = student.FirstName,
                    LastName = student.LastName,
                    Sex = student.Sex,
                    Birthdate = student.Birthdate,
                    Course = student.Course,
                    YearLevel = student.YearLevel,
                    Section = student.Section
                };

                return View(viewModel);
            }

            return RedirectToAction("List");
        }

        // Ito ang tatakbo kapag pinindot ang "Save" sa Edit page (POST)
        [HttpPost]
        public async Task<IActionResult> Edit(EditStudentViewModel viewModel)
        {
            var student = await dbContext.Students.FindAsync(viewModel.Id);

            if (student is not null)
            {
                student.StudentNo = viewModel.StudentNo;
                student.FirstName = viewModel.FirstName;
                student.LastName = viewModel.LastName;
                student.Sex = viewModel.Sex;
                student.Birthdate = viewModel.Birthdate;
                student.Course = viewModel.Course;
                student.YearLevel = viewModel.YearLevel;
                student.Section = viewModel.Section;

                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }

        // Ito ang tatakbo kapag pinindot ang "Delete" button (nasa loob ng Edit page)
        [HttpPost]
        public async Task<IActionResult> Delete(EditStudentViewModel viewModel)
        {
            var student = await dbContext.Students.FindAsync(viewModel.Id);

            if (student is not null)
            {
                dbContext.Students.Remove(student);
                await dbContext.SaveChangesAsync();
            }

            return RedirectToAction("List");
        }
    }
}