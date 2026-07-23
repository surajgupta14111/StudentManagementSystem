using System;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using StudentManagementSystem.Entities;

namespace StudentManagementSystem.Data
{
    public static class DbInitializer
    {
        public static void Initialize(ApplicationDbContext context)
        {
            context.Database.EnsureCreated();

            // Seed Admin User if none exists
            if (!context.Users.Any())
            {
                var adminUser = new User
                {
                    Username = "admin",
                    Email = "admin@zestindia.com",
                    PasswordHash = HashPassword("Admin@123"),
                    Role = "Admin",
                    CreatedDate = DateTime.UtcNow
                };

                context.Users.Add(adminUser);
                context.SaveChanges();
            }

            // Seed Sample Students if none exist
            if (!context.Students.Any())
            {
                var students = new[]
                {
                    new Student
                    {
                        Name = "Rahul Sharma",
                        Email = "rahul.sharma@example.com",
                        Age = 22,
                        Course = "Computer Science",
                        CreatedDate = DateTime.UtcNow
                    },
                    new Student
                    {
                        Name = "Priya Patel",
                        Email = "priya.patel@example.com",
                        Age = 21,
                        Course = "Information Technology",
                        CreatedDate = DateTime.UtcNow
                    },
                    new Student
                    {
                        Name = "Amit Kumar",
                        Email = "amit.kumar@example.com",
                        Age = 23,
                        Course = "Software Engineering",
                        CreatedDate = DateTime.UtcNow
                    }
                };

                context.Students.AddRange(students);
                context.SaveChanges();
            }
        }

        public static string HashPassword(string password)
        {
            using var sha256 = SHA256.Create();
            var bytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
            return Convert.ToBase64String(bytes);
        }
    }
}
