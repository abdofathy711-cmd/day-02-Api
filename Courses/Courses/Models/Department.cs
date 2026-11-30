using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Text.Json.Serialization;

namespace Courses.Models;

public class Department
{
    [Key]
    [JsonIgnore]                         // مش عايزين StID يظهر في الـ output
    public int StID { get; set; }

    [Required, MaxLength(50)]
    public string Name { get; set; } = string.Empty;

    [JsonIgnore]                         // مش عايزين قايمة الكورسات كلها تظهر
    public ICollection<Course> Courses { get; set; } = new List<Course>();

    [NotMapped]                          // property محسوبة، مش بتتخزن في الـ database
    public int NoOfCourses => Courses.Count;
}