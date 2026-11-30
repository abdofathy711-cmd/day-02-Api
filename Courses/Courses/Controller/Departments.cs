using Courses.Data;
using Courses.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Courses.Controllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentsController : ControllerBase
{
    private readonly AppDbContext _db;

    public DepartmentsController(AppDbContext db)
    {
        _db = db;
    }

    // Way 1: Customize serialization options
    // الـ entity نفسه بيرجع، والـ [JsonIgnore] + الـ computed property بيتحكموا في الـ output
    // GET api/departments/serialization
    [HttpGet("serialization")]
    public IActionResult GetWithSerializationOptions()
    {
        var departments = _db.Departments
            .Include(d => d.Courses)     // لازم، عشان NoOfCourses تتحسب صح
            .ToList();

        return Ok(departments);
    }

    // Way 2: Using DTO
    // GET api/departments/dto
    [HttpGet("dto")]
    public IActionResult GetWithDto()
    {
        var result = _db.Departments
            .Select(d => new DepartmentCourseCountDto(d.Name, d.Courses.Count))
            .ToList();

        return Ok(result);
    }
}