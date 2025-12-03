using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Web.Mvc;
using PagedList;

namespace UniversityManagement.Models
{
    // ViewModel for student search and filtering
    public class StudentSearchViewModel
    {
        // Properties for search criteria
        public string SearchString { get; set; } // Search by student name
        public string AddressFilter { get; set; } // Filter by address
        public int? CampusID { get; set; } // Filter by campus
        public DateTime? EnrollmentDateFrom { get; set; } // Filter by enrollment date range
        public DateTime? EnrollmentDateTo { get; set; } // Filter by enrollment date range

        // Sorting parameter
        public string SortOrder { get; set; }

        // Paging parameter
        public int? Page { get; set; }

        // Properties for results and dropdowns
        public IPagedList<Student> Students { get; set; } // Filtered students with paging
        public SelectList Campuses { get; set; } // Dropdown for campuses
        public string CampusName { get; set; } // Selected campus name for display

        // Constructor to initialize the list
        public StudentSearchViewModel()
        {
            Students = new PagedList<Student>(new List<Student>(), 1, 10);
        }
    }
}