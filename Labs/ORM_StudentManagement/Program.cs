
using Microsoft.EntityFrameworkCore;
using StudentApp.Data;
using StudentEntities.Entities;

class Program
{
    static async Task Main(string[] args)
    {
        using var context = new studentDbContext();

        Console.WriteLine("Student Management System");

        bool exit = false;

        while (!exit)
        {
            Console.WriteLine("\n1. Add Student");
            Console.WriteLine("2. Display Students");
            Console.WriteLine("3. Update Student");
            Console.WriteLine("4. Delete Student");
            Console.WriteLine("5. Exit");

            Console.Write("\nEnter choice: ");

            string? choice = Console.ReadLine();

            switch (choice)
            {
                case "1":
                    await AddStudent(context);
                    break;

                case "2":
                    await DisplayStudent(context);
                    break;

                case "3":
                    await UpdateStudent(context);
                    break;

                case "4":
                    await DeleteStudent(context);
                    break;

                case "5":
                    exit = true;
                    break;

                default:
                    Console.WriteLine("Invalid choice!");
                    break;
            }
        }
    }

    // INSERT
    static async Task AddStudent(studentDbContext context)
    {
        Console.Write("Enter Name: ");
        string? name = Console.ReadLine();

        Console.Write("Enter Email: ");
        string? email = Console.ReadLine();

        Console.Write("Enter Age: ");
        int.TryParse(Console.ReadLine(), out int age);

        Console.Write("Enter Course: ");
        string? course = Console.ReadLine();

        Student student = new Student
        {
            StudentName = name,
            Email = email,
            Studentage = age,
            StudentCourse = course
        };

        context.Students.Add(student);

        await context.SaveChangesAsync();

        Console.WriteLine(
            $"Student Added Successfully. ID: {student.StudentId}");
    }

    // SELECT
    static async Task DisplayStudent(studentDbContext context)
    {
        var students = await context.Students
                                    .AsNoTracking()
                                    .ToListAsync();

        Console.WriteLine("\nStudent Records");
        Console.WriteLine("--------------------------------");

        foreach (var std in students)
        {
            Console.WriteLine(
                $"{std.StudentId} | {std.StudentName} | {std.Email} | {std.Studentage} | {std.StudentCourse}");
        }
    }

    // UPDATE
    static async Task UpdateStudent(studentDbContext context)
    {
        Console.Write("Enter Student ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Student ID.");
            return;
        }

        var student = await context.Students.FindAsync(id);

        if (student == null)
        {
            Console.WriteLine("Student Not Found!");
            return;
        }

        Console.Write("Enter New Name: ");
        student.StudentName = Console.ReadLine();

        Console.Write("Enter New Email: ");
        student.Email = Console.ReadLine();

        Console.Write("Enter New Age: ");
        int.TryParse(Console.ReadLine(), out int age);
        student.Studentage = age;

        Console.Write("Enter New Course: ");
        student.StudentCourse = Console.ReadLine();

        await context.SaveChangesAsync();

        Console.WriteLine("Student Updated Successfully!");
    }

    // DELETE
    static async Task DeleteStudent(studentDbContext context)
    {
        Console.Write("Enter Student ID: ");

        if (!int.TryParse(Console.ReadLine(), out int id))
        {
            Console.WriteLine("Invalid Student ID.");
            return;
        }

        var student = await context.Students.FindAsync(id);

        if (student == null)
        {
            Console.WriteLine("Student Not Found!");
            return;
        }

        context.Students.Remove(student);

        await context.SaveChangesAsync();

        Console.WriteLine("Student Deleted Successfully!");
    }
}