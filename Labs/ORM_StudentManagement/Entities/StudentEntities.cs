using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace StudentEntities.Entities;

[Table("students")]
public class Student
{
    [Key]
    [Column("id")]
    [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
    public int StudentId { get; set; }

    [Column("name", TypeName = "varchar(100)")]
    public string? StudentName { get; set; }

    [Column("email", TypeName = "varchar(100)")]
    public string? Email { get; set; }

    [Column("age", TypeName = "int")]
    public int Studentage { get; set; }

    [Column("course", TypeName = "varchar(100)")]
    public string? StudentCourse { get; set; }
}