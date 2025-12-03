using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace UniversityManagement.Models
{
    public class UniversityCampus
    {
        [Key]
        public int ID { get; set; }

        [Required(ErrorMessage = "Campus name is required")]
        [Display(Name = "Campus Name")]
        [StringLength(100, ErrorMessage = "Name cannot exceed 100 characters")]
        public string Name { get; set; }

        // Navigation property - Collection of Students belonging to this campus
        // This implements the one-to-many relationship
        public virtual ICollection<Student> Students { get; set; }
    }
}