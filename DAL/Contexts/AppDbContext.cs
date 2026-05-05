using Microsoft.EntityFrameworkCore;
using Admin_Task.Models.Base;

namespace Admin_Task.DAL.Contexts;

public class AppDbContext : DbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

    public DbSet<Project> Projects { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>().HasData(
            new Project
            {
                Id = 1,
                Title = "Website Builder",
                Category = "Marketing",
                ImageUrl = "/images/projects/project1.jpg",
                
            },
            new Project
            {
                Id = 2,
                Title = "SEO Optimization",
                Category = "SEO",
                ImageUrl = "/images/projects/project2.jpg",
                
            },
            new Project
            {
                Id = 3,
                Title = "Social Media",
                Category = "Marketing",
                ImageUrl = "/images/projects/project3.jpg",
                
            },
            new Project
            {
                Id = 4,
                Title = "E-Commerce",
                Category = "Development",
                ImageUrl = "/images/projects/project4.jpg",
               
            },
            new Project
            {
                Id = 5,
                Title = "Mobile App",
                Category = "Development",
                ImageUrl = "/images/projects/project5.jpg",
               
            }
        );
    }
}