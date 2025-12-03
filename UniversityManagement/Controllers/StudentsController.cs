using PagedList;
using System;
using System.Collections.Generic;
using System.Data.Entity;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web.Mvc;
using UniversityManagement.DAL;
using UniversityManagement.Models;

namespace UniversityManagement.Controllers
{
    public class StudentsController : Controller
    {
        private UniversityDbContext db = new UniversityDbContext();

        // GET: Students
        // Main action for searching, filtering, sorting and paging students
        public ActionResult Index(string searchString, string addressFilter, int? campusID, string sortOrder, int? page)
        {
            // Sorting parameters
            ViewBag.IDSortParam = sortOrder == "ID" ? "id_desc" : "ID";
            ViewBag.NameSortParam = sortOrder == "name" ? "name_desc" : "name";
            ViewBag.DateSortParam = sortOrder == "Date" ? "date_desc" : "Date";
            ViewBag.AddressSortParam = sortOrder == "Address" ? "address_desc" : "Address";
            ViewBag.CampusSortParam = sortOrder == "Campus" ? "campus_desc" : "Campus";
            ViewBag.CurrentSort = sortOrder;

            // Maintain search filters
            ViewBag.CurrentFilter = searchString;
            ViewBag.CurrentAddressFilter = addressFilter;
            ViewBag.CurrentCampusID = campusID;

            IQueryable<Student> students = db.Students.Include(s => s.Campus);

            // Apply name search filter
            if (!String.IsNullOrEmpty(searchString))
            {
                students = students.Where(s => s.Name.Contains(searchString));
            }

            // Apply address filter
            if (!String.IsNullOrEmpty(addressFilter))
            {
                students = students.Where(s => s.Address.Contains(addressFilter));
            }

            // Apply campus filter
            if (campusID.HasValue)
            {
                students = students.Where(s => s.CampusID == campusID);
            }

            // Apply sorting - 默认按ID升序排序
            switch (sortOrder)
            {
                case "name":
                    students = students.OrderBy(s => s.Name);
                    break;
                case "name_desc":
                    students = students.OrderByDescending(s => s.Name);
                    break;
                case "Date":
                    students = students.OrderBy(s => s.EnrollmentDate);
                    break;
                case "date_desc":
                    students = students.OrderByDescending(s => s.EnrollmentDate);
                    break;
                case "Address":
                    students = students.OrderBy(s => s.Address);
                    break;
                case "address_desc":
                    students = students.OrderByDescending(s => s.Address);
                    break;
                case "Campus":
                    students = students.OrderBy(s => s.Campus.Name);
                    break;
                case "campus_desc":
                    students = students.OrderByDescending(s => s.Campus.Name);
                    break;
                case "id_desc":
                    students = students.OrderByDescending(s => s.ID);
                    break;
                default: // 默认按ID升序排序
                    students = students.OrderBy(s => s.ID);
                    sortOrder = "ID";
                    break;
            }

            // Paging configuration
            int pageSize = 5; // Number of items per page
            int pageNumber = (page ?? 1);

            // Populate ViewBag for campus dropdown with student counts
            var campusesWithCounts = db.UniversityCampuses
                .Select(c => new
                {
                    CampusID = c.ID,
                    CampusName = c.Name,
                    StudentCount = c.Students.Count
                })
                .ToList();

            var campusList = campusesWithCounts
                .Select(c => new SelectListItem
                {
                    Value = c.CampusID.ToString(),
                    Text = $"{c.CampusName} ({c.StudentCount})"
                })
                .ToList();

            campusList.Insert(0, new SelectListItem { Value = "", Text = "All Campuses" });
            ViewBag.CampusID = new SelectList(campusList, "Value", "Text", campusID);

            // Pass search string to layout for navbar search box
            ViewBag.NavbarSearchString = searchString;

            // Return paginated list to view
            return View(students.ToPagedList(pageNumber, pageSize));
        }

        // GET: Students/Search
        // Advanced search using ViewModel with sorting and paging
        public ActionResult Search(StudentSearchViewModel searchModel)
        {
            // Set default values if not provided
            searchModel.Page = searchModel.Page ?? 1;
            searchModel.SortOrder = string.IsNullOrEmpty(searchModel.SortOrder) ? "name" : searchModel.SortOrder;

            // Start with all students
            var students = db.Students.Include(s => s.Campus).AsQueryable();

            // Apply name search filter
            if (!string.IsNullOrEmpty(searchModel.SearchString))
            {
                students = students.Where(s => s.Name.Contains(searchModel.SearchString));
            }

            // Apply address filter
            if (!string.IsNullOrEmpty(searchModel.AddressFilter))
            {
                students = students.Where(s => s.Address.Contains(searchModel.AddressFilter));
            }

            // Apply campus filter
            if (searchModel.CampusID.HasValue)
            {
                students = students.Where(s => s.CampusID == searchModel.CampusID);
            }

            // Apply enrollment date range filter
            if (searchModel.EnrollmentDateFrom.HasValue)
            {
                students = students.Where(s => s.EnrollmentDate >= searchModel.EnrollmentDateFrom);
            }

            if (searchModel.EnrollmentDateTo.HasValue)
            {
                students = students.Where(s => s.EnrollmentDate <= searchModel.EnrollmentDateTo);
            }

            // Apply sorting
            switch (searchModel.SortOrder)
            {
                case "name_desc":
                    students = students.OrderByDescending(s => s.Name);
                    break;
                case "date":
                    students = students.OrderBy(s => s.EnrollmentDate);
                    break;
                case "date_desc":
                    students = students.OrderByDescending(s => s.EnrollmentDate);
                    break;
                case "address":
                    students = students.OrderBy(s => s.Address);
                    break;
                case "address_desc":
                    students = students.OrderByDescending(s => s.Address);
                    break;
                case "campus":
                    students = students.OrderBy(s => s.Campus.Name);
                    break;
                case "campus_desc":
                    students = students.OrderByDescending(s => s.Campus.Name);
                    break;
                default:
                    students = students.OrderBy(s => s.Name);
                    break;
            }

            // Paging
            int pageSize = 5;
            int pageNumber = searchModel.Page.Value;

            // Populate the ViewModel with results and dropdown data
            searchModel.Students = students.ToPagedList(pageNumber, pageSize);

            // Create campuses dropdown with student counts
            var campusesWithCounts = db.UniversityCampuses
                .Select(c => new
                {
                    CampusID = c.ID,
                    CampusName = c.Name,
                    StudentCount = c.Students.Count
                })
                .ToList();

            var campusList = campusesWithCounts
                .Select(c => new SelectListItem
                {
                    Value = c.CampusID.ToString(),
                    Text = $"{c.CampusName} ({c.StudentCount})"
                })
                .ToList();

            campusList.Insert(0, new SelectListItem { Value = "", Text = "All Campuses" });
            searchModel.Campuses = new SelectList(campusList, "Value", "Text", searchModel.CampusID);

            // Pass search string to layout for navbar search box
            ViewBag.NavbarSearchString = searchModel.SearchString;

            return View(searchModel);
        }

        // GET: Students/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            Student student = db.Students
                .Include(s => s.Campus)
                .FirstOrDefault(s => s.ID == id);

            if (student == null)
            {
                return HttpNotFound();
            }

            return View(student);
        }

        // GET: Students/Create
        public ActionResult Create()
        {
            // Populate dropdown with campuses with student counts
            var campusesWithCounts = db.UniversityCampuses
                .Select(c => new
                {
                    CampusID = c.ID,
                    CampusName = c.Name,
                    StudentCount = c.Students.Count
                })
                .ToList();

            var campusList = campusesWithCounts
                .Select(c => new SelectListItem
                {
                    Value = c.CampusID.ToString(),
                    Text = $"{c.CampusName} ({c.StudentCount})"
                })
                .ToList();

            ViewBag.CampusID = new SelectList(campusList, "Value", "Text");

            return View();
        }

        // POST: Students/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Create([Bind(Include = "ID,Name,Address,EnrollmentDate,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Students.Add(student);
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Repopulate dropdown if validation fails
            var campusesWithCounts = db.UniversityCampuses
                .Select(c => new
                {
                    CampusID = c.ID,
                    CampusName = c.Name,
                    StudentCount = c.Students.Count
                })
                .ToList();

            var campusList = campusesWithCounts
                .Select(c => new SelectListItem
                {
                    Value = c.CampusID.ToString(),
                    Text = $"{c.CampusName} ({c.StudentCount})"
                })
                .ToList();

            ViewBag.CampusID = new SelectList(campusList, "Value", "Text", student.CampusID);

            return View(student);
        }

        // GET: Students/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            Student student = db.Students.Find(id);

            if (student == null)
            {
                return HttpNotFound();
            }

            // Populate dropdown with campuses and counts
            var campusesWithCounts = db.UniversityCampuses
                .Select(c => new
                {
                    CampusID = c.ID,
                    CampusName = c.Name,
                    StudentCount = c.Students.Count
                })
                .ToList();

            var campusList = campusesWithCounts
                .Select(c => new SelectListItem
                {
                    Value = c.CampusID.ToString(),
                    Text = $"{c.CampusName} ({c.StudentCount})"
                })
                .ToList();

            ViewBag.CampusID = new SelectList(campusList, "Value", "Text", student.CampusID);

            return View(student);
        }

        // POST: Students/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit([Bind(Include = "ID,Name,Address,EnrollmentDate,CampusID")] Student student)
        {
            if (ModelState.IsValid)
            {
                db.Entry(student).State = EntityState.Modified;
                db.SaveChanges();
                return RedirectToAction("Index");
            }

            // Repopulate dropdown if validation fails
            var campusesWithCounts = db.UniversityCampuses
                .Select(c => new
                {
                    CampusID = c.ID,
                    CampusName = c.Name,
                    StudentCount = c.Students.Count
                })
                .ToList();

            var campusList = campusesWithCounts
                .Select(c => new SelectListItem
                {
                    Value = c.CampusID.ToString(),
                    Text = $"{c.CampusName} ({c.StudentCount})"
                })
                .ToList();

            ViewBag.CampusID = new SelectList(campusList, "Value", "Text", student.CampusID);

            return View(student);
        }

        // GET: Students/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
            {
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest);
            }

            Student student = db.Students.Find(id);

            if (student == null)
            {
                return HttpNotFound();
            }

            return View(student);
        }

        // POST: Students/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            Student student = db.Students.Find(id);
            db.Students.Remove(student);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        // Quick search action for navbar search (optional)
        public ActionResult QuickSearch(string searchString)
        {
            if (!string.IsNullOrEmpty(searchString))
            {
                return RedirectToAction("Index", new { searchString = searchString });
            }

            return RedirectToAction("Index");
        }

        // GET: Students/SeedData
        // Action to seed initial data (for testing purposes)
        public ActionResult SeedData()
        {
            try
            {
                // Create a new instance of Configuration to access the Seed method
                var config = new UniversityManagement.Migrations.Configuration();

                // We need to use reflection to call the protected Seed method
                var context = db;

                // Instead of trying to call the protected Seed method directly,
                // we can create a simple seed method here or use another approach

                // Clear existing data first
                db.Students.RemoveRange(db.Students);
                db.UniversityCampuses.RemoveRange(db.UniversityCampuses);
                db.SaveChanges();

                // Manually seed the data (copy from Configuration.cs)
                SeedManualData();

                TempData["Message"] = "Database seeded successfully with initial data.";
                TempData["MessageType"] = "success";
            }
            catch (Exception ex)
            {
                TempData["Message"] = $"Error seeding data: {ex.Message}";
                TempData["MessageType"] = "danger";
            }

            return RedirectToAction("Index");
        }

        // Manual seed method
        private void SeedManualData()
        {
            // Seed University Campuses
            var campus1 = new UniversityCampus { Name = "Main Campus" };
            var campus2 = new UniversityCampus { Name = "North Campus" };
            var campus3 = new UniversityCampus { Name = "South Campus" };
            var campus4 = new UniversityCampus { Name = "Downtown Campus" };
            var campus5 = new UniversityCampus { Name = "West Campus" };

            db.UniversityCampuses.AddOrUpdate(
                c => c.Name,
                campus1,
                campus2,
                campus3,
                campus4,
                campus5
            );

            db.SaveChanges();

            // Seed Students with diverse data for testing
            db.Students.AddOrUpdate(
                s => s.Name,
                // Main Campus Students
                new Student
                {
                    Name = "John Smith",
                    Address = "123 Main Street, Cityville",
                    EnrollmentDate = new DateTime(2023, 9, 1),
                    CampusID = campus1.ID
                },
                new Student
                {
                    Name = "Emma Johnson",
                    Address = "456 Oak Avenue, Townsville",
                    EnrollmentDate = new DateTime(2023, 8, 15),
                    CampusID = campus1.ID
                },
                new Student
                {
                    Name = "William Miller",
                    Address = "789 Pine Road, Villageton",
                    EnrollmentDate = new DateTime(2023, 9, 12),
                    CampusID = campus1.ID
                },
                new Student
                {
                    Name = "Sophia Brown",
                    Address = "101 Elm Boulevard, Hamlet City",
                    EnrollmentDate = new DateTime(2023, 8, 20),
                    CampusID = campus1.ID
                },

                // North Campus Students
                new Student
                {
                    Name = "Michael Davis",
                    Address = "202 Maple Lane, Northtown",
                    EnrollmentDate = new DateTime(2023, 9, 10),
                    CampusID = campus2.ID
                },
                new Student
                {
                    Name = "Olivia Wilson",
                    Address = "303 Cedar Drive, Uptown",
                    EnrollmentDate = new DateTime(2023, 8, 25),
                    CampusID = campus2.ID
                },
                new Student
                {
                    Name = "Ava Taylor",
                    Address = "404 Birch Street, Highlands",
                    EnrollmentDate = new DateTime(2023, 8, 30),
                    CampusID = campus2.ID
                },

                // South Campus Students
                new Student
                {
                    Name = "James Martinez",
                    Address = "505 Walnut Avenue, Southside",
                    EnrollmentDate = new DateTime(2023, 9, 5),
                    CampusID = campus3.ID
                },
                new Student
                {
                    Name = "Benjamin Anderson",
                    Address = "606 Spruce Road, Riverside",
                    EnrollmentDate = new DateTime(2023, 9, 8),
                    CampusID = campus3.ID
                },
                new Student
                {
                    Name = "Mia Thomas",
                    Address = "707 Fir Boulevard, Lakeside",
                    EnrollmentDate = new DateTime(2023, 8, 18),
                    CampusID = campus3.ID
                },

                // Downtown Campus Students
                new Student
                {
                    Name = "Charlotte White",
                    Address = "808 Ash Street, Downtown",
                    EnrollmentDate = new DateTime(2023, 9, 3),
                    CampusID = campus4.ID
                },
                new Student
                {
                    Name = "Daniel Harris",
                    Address = "909 Poplar Avenue, City Center",
                    EnrollmentDate = new DateTime(2023, 8, 22),
                    CampusID = campus4.ID
                },
                new Student
                {
                    Name = "Amelia Clark",
                    Address = "1010 Willow Lane, Central District",
                    EnrollmentDate = new DateTime(2023, 9, 15),
                    CampusID = campus4.ID
                },

                // West Campus Students
                new Student
                {
                    Name = "Matthew Lewis",
                    Address = "1111 Cherry Street, Westend",
                    EnrollmentDate = new DateTime(2023, 8, 28),
                    CampusID = campus5.ID
                },
                new Student
                {
                    Name = "Harper Walker",
                    Address = "1212 Sycamore Road, Westwood",
                    EnrollmentDate = new DateTime(2023, 9, 20),
                    CampusID = campus5.ID
                },
                new Student
                {
                    Name = "Ethan Hall",
                    Address = "1313 Magnolia Drive, Sunset Valley",
                    EnrollmentDate = new DateTime(2023, 8, 10),
                    CampusID = campus5.ID
                }
            );

            db.SaveChanges();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}