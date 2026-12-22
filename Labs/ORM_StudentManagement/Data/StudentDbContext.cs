using Microsoft.EntityFrameworkCore;
using StudentEntities.Entities;

namespace StudentApp.Data;

public class studentDbContext : DbContext
{
    public DbSet<Student> Students { get; set; }

    protected override void OnConfiguring(
        DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            string connectionString =
                "Server=localhost;Port=3306;Database=student_management;User ID=root;Password=password;";

            optionsBuilder.UseMySQL(connectionString);
        }
    }
}