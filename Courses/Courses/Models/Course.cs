using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;

namespace Courses.Models;

public class Course
{
    [Key]
    public int ID { get; set; }

    [MaxLength(50)]
    public string? Crs_name { get; set; }

    [MaxLength(150)]
    public string? crs_desc { get; set; }

    public int? Duration { get; set; }

    // Foreign Key (nullable عشان الكورسات القديمة اللي في الـ database)
    public int? DepartmentId { get; set; }

    [JsonIgnore]
    public Department? Department { get; set; }
}