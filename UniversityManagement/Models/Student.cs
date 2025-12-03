using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace UniversityManagement.Models
{
    public class Student
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Student name is required")]
        [Display(Name = "Student Name")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Name must be between 2 and 50 characters")]
        [RegularExpression(@"^[A-Za-z\s]+$", ErrorMessage = "Name can only contain letters and spaces")]
        public string Name { get; set; }

        [Required(ErrorMessage = "Address is required")]
        [Display(Name = "Address")]
        [StringLength(100, ErrorMessage = "Address cannot exceed 100 characters")]
        [DataType(DataType.MultilineText)]
        public string Address { get; set; }

        [Display(Name = "Enrollment Date")]
        [DataType(DataType.Date)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime EnrollmentDate { get; set; }

        // Foreign key for University Campus
        [ForeignKey("Campus")]
        [Display(Name = "Campus")]
        [Required(ErrorMessage = "Please select a campus")]
        public int CampusID { get; set; }

        // Navigation property - Reference to the University Campus
        public virtual UniversityCampus Campus { get; set; }
    }
}