using System.Data.Entity;
using UniversityManagement.Models;

namespace UniversityManagement.DAL
{
    // Database context class for University management system
    public class UniversityDbContext : DbContext
    {
        // Constructor specifying connection string name
        public UniversityDbContext() : base("UniversityDbContext")
        {
        }

        // DbSet for UniversityCampuses table
        public DbSet<UniversityCampus> UniversityCampuses { get; set; }

        // DbSet for Students table
        public DbSet<Student> Students { get; set; }

        // Configure model relationships and constraints
        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Configure one-to-many relationship
            modelBuilder.Entity<Student>()
                .HasRequired(s => s.Campus)           // Student requires a Campus
                .WithMany(c => c.Students)            // Campus has many Students
                .HasForeignKey(s => s.CampusID);      // Foreign key is CampusID

            base.OnModelCreating(modelBuilder);
        }
    }
}