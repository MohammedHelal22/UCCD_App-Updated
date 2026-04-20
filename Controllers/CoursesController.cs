using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UCCD_App.Dto;
using UCCD_App.Models;
using Type = UCCD_App.Models.Type;
using UCCD_App.Repo;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Authorization;

namespace UCCD_App.Controllers;

[Route("api/[controller]")]
[ApiController]
public class CoursesController : ControllerBase
{
    private readonly IGenericRepo<Course> courseRepo;

    public CoursesController(IGenericRepo<Course> courseRepo)
    {
        this.courseRepo = courseRepo;
    }

    [HttpGet]
    public async Task<ActionResult<CourseResponseDto>> GetAll()
    {
        var Courses = await courseRepo.GetAllAsync();
        return Ok(Courses.Select(c => new CourseResponseDto
        {
            Id = c.Id,
            Name = c.Name,
            Capacity = c.Capacity,
            CertificationFee = c.CertificationFee,
            Duration = c.Duration,
            Price = c.Price,
            StartDate = c.StartDate,
            Type = c.Type.ToString(),
        }));
    }

    [HttpGet("id")]
    public async Task<ActionResult<CourseResponseDto>> GetByID(int id)
    {
        var course = await courseRepo.GetByIdAsync(id);
        if (course == null)
            return NotFound();

        return Ok(course);
    }

    [HttpPost,Authorize(Roles ="Admin")]
    public async Task<ActionResult<CourseResponseDto>> Create(CreateCourseDto courseDto)
    {
        await courseRepo.AddAsync(new Course
        {
            Name = courseDto.Name,
            Capacity = courseDto.Capacity,
            CertificationFee = courseDto.CertificationFee,
            Duration = courseDto.Duration,
            Price = courseDto.Price,
            StartDate = courseDto.StartDate,
            Type = (Type)Enum.Parse(typeof(Type), courseDto.Type)
        });

        return Ok(courseDto);
    }

    [HttpPut, Authorize(Roles = "Admin")]
    public async Task<ActionResult<CourseResponseDto>> Update(CourseResponseDto courseDto)
    {
        var course = await courseRepo.GetByIdAsync(courseDto.Id);
        if (course == null)
            return NotFound();

        course.Name = courseDto.Name;
        course.Capacity = courseDto.Capacity;
        course.CertificationFee = courseDto.CertificationFee;
        course.Duration = courseDto.Duration;
        course.Price = courseDto.Price;
        course.StartDate = courseDto.StartDate;
        course.Type = (Type)Enum.Parse(typeof(Type), courseDto.Type);

        courseRepo.Update(course);

        return courseDto;
    }

    [HttpDelete("{id}"), Authorize(Roles = "Admin")]
    public async Task<ActionResult<bool>> Delete(int id)
    {
        await courseRepo.Delete(id);
        return Ok(true);
    }

}
