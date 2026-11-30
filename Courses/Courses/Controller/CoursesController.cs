using Courses.Data;
using Courses.Models;
using Microsoft.AspNetCore.Mvc;

namespace Courses.Controllers;

[ApiController]
[Route("api/[controller]")]
public class CoursesController : ControllerBase
{
    private readonly AppDbContext _db;

    public CoursesController(AppDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Get()
    {
        var courses = _db.Courses.ToList();
        if (courses.Count == 0)
            return NotFound();
        return Ok(courses);
    }

    [HttpDelete("{id:int}")]
    public IActionResult DeleteCourse(int id)
    {
        var course = _db.Courses.Find(id);
        if (course == null)
            return NotFound();

        _db.Courses.Remove(course);
        _db.SaveChanges();
        return Ok(_db.Courses.ToList());
    }

    [HttpPut("{id:int}")]
    public IActionResult Put(int id, [FromBody] Course course)
    {
        if (id != course.ID)
            return BadRequest();

        var existing = _db.Courses.Find(id);
        if (existing == null)
            return NotFound();

        existing.Crs_name = course.Crs_name;
        existing.crs_desc = course.crs_desc;
        existing.Duration = course.Duration;
        _db.SaveChanges();
        return NoContent();
    }

    [HttpPost]
    public IActionResult Post([FromBody] Course? course)
    {
        if (course == null)
            return BadRequest();

        course.ID = 0;
        _db.Courses.Add(course);
        _db.SaveChanges();
        return CreatedAtAction(nameof(GetById), new { id = course.ID }, course);
    }

    [HttpGet("{id:int}")]
    public IActionResult GetById(int id)
    {
        var course = _db.Courses.Find(id);
        if (course == null)
            return NotFound();
        return Ok(course);
    }

    [HttpGet("name/{name}")]
    public IActionResult CouseByName(string name)
    {
        var course = _db.Courses.FirstOrDefault(c => c.Crs_name == name);
        if (course == null)
            return NotFound();
        return Ok(course);
    }
}