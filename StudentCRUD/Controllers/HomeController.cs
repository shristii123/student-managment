using System;
using System.Diagnostics;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using StudentCRUD.Models;
using StudentCRUD.Models.ViewModel;



namespace StudentCRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly StudentdbContext context;

        public HomeController(StudentdbContext context)
        {
            this.context = context;
        }

        // Display list of students
        //public async Task<IActionResult> Index()
        //{
        //    var students = await context.Students.ToListAsync();
        //    return View(students);
        //}
        public async Task<IActionResult> Index()
        {
            // Fetch the students from the database
            var students = await context.Students.ToListAsync();

            // Map the list of Student entities to a list of StudentVM
            var model = students.Select(stud => new StudentVM
            {
                StudentId = stud.StudentId,
                FirstName = stud.FirstName,
                LastName = stud.LastName,
                Gender = stud.Gender,
                Saddress = stud.Saddress,
                Faculty = stud.Faculty,
                Email = stud.Email,
                MobileNumber = stud.MobileNumber,
                CreatedBy = stud.CreatedBy,
                UpdatedBy = stud.UpdatedBy,
                CreatedOn = stud.CreatedOn,
                UpdatedOn = stud.UpdatedOn,
                Active = stud.Active
            }).ToList();

            // Pass the ViewModel list to the view
            return View(model);
        }


        // GET: Create student
        public IActionResult Create()
        {
            AddStudentViewModel model = new AddStudentViewModel();
            return View(model);
        }

        //POST: Create student
        [HttpPost]
        [ValidateAntiForgeryToken] // Protect against CSRF attacks
        public async Task<IActionResult> Create(AddStudentViewModel viewModel)
        {
            if (ModelState.IsValid)
            {
                var student = new Student
                {
                    FirstName = viewModel.FirstName,
                    LastName = viewModel.LastName,
                    Gender = viewModel.Gender,
                    Saddress = viewModel.Saddress,
                    Faculty = viewModel.Faculty,
                    Email = viewModel.Email,
                    MobileNumber = viewModel.MobileNumber,
                    CreatedBy = "admin",
                    UpdatedBy = "",
                    CreatedOn = DateTime.Now,
                    UpdatedOn = null,
                    Active = true
                };

                await context.Students.AddAsync(student);
                await context.SaveChangesAsync();
                return RedirectToAction("Index");
            }

            return View();
        }


        //    // If the model is invalid, redisplay the form with errors
        //    return View(viewModel);
        //}
        // GET: Create Guardian
     
        [HttpGet]
        public IActionResult StudentGuardian(int studentId)
        {
            var model = new Guardian
            {
                StudentId = studentId // This ensures the model has the correct StudentId.
            };
            return View(model);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> StudentGuardian(Guardian viewModel)
        {
            // Check if the model is valid
            if (!ModelState.IsValid)
            {
                // Log all validation errors
                foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                {
                    Console.WriteLine(error.ErrorMessage);
                }

                // Return the same view with the invalid model so that user can fix the errors
                return View(viewModel);
            }

            // If validation is successful, create and save the guardian
            var guardian = new Guardian
            {
                StudentId = viewModel.StudentId,
                GuardianName = viewModel.GuardianName,
                ContactNumber = viewModel.ContactNumber,
                Relationship = viewModel.Relationship,
            };

            await context.Guardians.AddAsync(guardian);
            await context.SaveChangesAsync();

            // Redirect to Index action after successful creation
            return RedirectToAction("Index");
        }


        //POST: Create Guardian
        //[HttpPost]
        //[ValidateAntiForgeryToken]
        //public async Task<IActionResult> StudentGuardian(Guardian viewModel)
        //{
        //    if (ModelState.IsValid)
        //    {
        //        // Ensure StudentId is being correctly passed through the form
        //        var guardian = new Guardian
        //        {
        //            StudentId = viewModel.StudentId, // This should be populated from the form's hidden field
        //            GuardianName = viewModel.GuardianName,
        //            ContactNumber = viewModel.ContactNumber,
        //            Relationship = viewModel.Relationship,
        //        };

        //        await context.Guardians.AddAsync(guardian);
        //        await context.SaveChangesAsync();

        //        // Redirect to Index action after successful addition
        //        return RedirectToAction("Index");
        //    }

        //    // If validation failed, return the model back to the view with validation errors
        //    return View(viewModel);
        //}



        // GET: Edit student
        public async Task<IActionResult> Edit(int id)
        {
            //db associated models
            var students = await context.Students.ToListAsync();
            var marks = await context.Marks.ToListAsync();
            //vm assiciated models for View binding
            List<StudentMarksVM> lstStudentMarks = new List<StudentMarksVM>();

            foreach (var item in students)
            {
                StudentMarksVM objStud = new StudentMarksVM();

                objStud.StudentId = item.StudentId;
                objStud.StudentName = item.FirstName + ' ' + item.LastName;
                objStud.Gender = item.Gender;
                objStud.Saddress = item.Saddress;

                var markForThisStudent =
                    marks.Where(t => t.StudentId == item.StudentId).ToList();




                foreach (var itemMark in markForThisStudent)
                {
                    MarksVM objMark = new MarksVM();
                    objMark.SubjectName = itemMark.SubjectName;
                    objMark.ExamName = itemMark.ExamName;
                    objMark.MarksObtained = itemMark.MarksObtained;

                    objStud.Marks.Add(objMark);

                }

                lstStudentMarks.Add(objStud);

            }



            var student = await context.Students.FindAsync(id);

            return View(student);

        }


        // POST: Edit student
        [HttpPost]
        public async Task<IActionResult> Edit(Student viewModel)
        {

            var student = await context.Students.FindAsync(viewModel.StudentId);
            if (student is not null)
            {
                student.FirstName = viewModel.FirstName;
                student.LastName = viewModel.LastName;
                student.Gender = viewModel.Gender;
                student.Saddress = viewModel.Saddress;
                student.Faculty = viewModel.Faculty;
                student.Email = viewModel.Email;
                student.MobileNumber = viewModel.MobileNumber;
                //student.CreatedBy = viewModel.CreatedBy;
                //student.UpdatedBy = viewModel.UpdatedBy;
                //student.CreatedOn = viewModel.CreatedOn;
                //student.UpdatedOn = viewModel.UpdatedOn;
                //student.Active = viewModel.Active;



                await context.SaveChangesAsync();

            }
            return RedirectToAction("Index");
        }
        //public async Task<IActionResult> StudentMarks()
        //{
        //    //Fetch data from the database (students and marks tables)
        //    var students = await context.Students.ToListAsync();
        //    var marks = await context.Marks.ToListAsync();
        //    return View();
        //}

        public async Task<IActionResult> StudentMarks()
        {
            // Fetch data from the database (students and marks tables)
            var students = await context.Students.ToListAsync();
            var marks = await context.Marks.ToListAsync();

            // ViewModel list to hold data for binding to the view
            List<StudentMarksVM> lstStudentMarks = new List<StudentMarksVM>();

            // Loop through each student
            foreach (var item in students)
            {
                // Create a new instance of StudentMarksVM
                StudentMarksVM objStud = new StudentMarksVM
                {
                    StudentId = item.StudentId,
                    StudentName = $"{item.FirstName} {item.LastName}",
                    Gender = item.Gender,
                    Saddress = item.Saddress
                };

                // Get marks associated with the current student
                var markForThisStudent = marks.Where(t => t.StudentId == item.StudentId).ToList();

                // Loop through each mark and add it to the student's Marks list
                foreach (var itemMark in markForThisStudent)
                {
                    MarksVM objMark = new MarksVM
                    {
                        SubjectName = itemMark.SubjectName,
                        ExamName = itemMark.ExamName,
                        MarksObtained = itemMark.MarksObtained
                    };

                    objStud.Marks.Add(objMark);
                }

                // Add the populated StudentMarksVM object to the list
                lstStudentMarks.Add(objStud);
            }

            // Return the list to the view
            return View(lstStudentMarks);
        }
        // GET: Details of student
        public async Task<IActionResult> Details(int id)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // GET: Delete student
        public async Task<IActionResult> Delete(int id)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null) return NotFound();

            return View(student);
        }

        // POST: Delete confirmed
        [HttpPost, ActionName("Delete")]
        public async Task<IActionResult> DeleteConfirmed(int id)
        {
            var student = await context.Students.FindAsync(id);
            if (student == null) return NotFound();

            var relatedMarks = context.Marks.Where(m => m.StudentId == id);
            context.Marks.RemoveRange(relatedMarks);

            context.Students.Remove(student);
            await context.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        // Privacy Page
        public IActionResult Privacy()
        {
            return View();
        }
    }
}
