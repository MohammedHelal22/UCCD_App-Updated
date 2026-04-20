using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UCCD_App.Context;
using UCCD_App.Dto;
using UCCD_App.Models;


namespace UCCD_App.Controllers;

[ApiController]
[Route("api/[controller]")]
public class StudentCourseController : ControllerBase
{
    private readonly AppDbContext _context;

    public StudentCourseController(AppDbContext context)
    {
        _context = context;
    }

    [Authorize(Roles = "Student")]
    [HttpPost("enroll")]
    public async Task<IActionResult> Enroll(int studentId, int courseId)
    {
        var exists = await _context.StudentCourses
            .AnyAsync(sc => sc.StudentId == studentId && sc.CouresId == courseId);

        if (exists)
        {
            return BadRequest(new ApiResponse<string>
            {
                Success = false,
                Message = "Student already enrolled"
            });
        }

        var course = await _context.Courses
            .FirstOrDefaultAsync(c => c.Id == courseId);

        if (course == null)
        {
            return NotFound(new ApiResponse<string>
            {
                Success = false,
                Message = "Course not found"
            });
        }

        var approvedCount = await _context.StudentCourses
            .CountAsync(sc =>
                sc.CouresId == courseId &&
                sc.StudentStatus == StudentStatus.Aproved);

        var status = approvedCount >= course.Capacity
            ? StudentStatus.Rejected
            : StudentStatus.Aproved;

        var enrollment = new StudentCourse
        {
            StudentId = studentId,
            CouresId = courseId,
            StudentStatus = status
        };

        _context.StudentCourses.Add(enrollment);
        await _context.SaveChangesAsync();

        return Ok(new ApiResponse<EnrollmentResponseDto>
        {
            Success = true,
            Data = new EnrollmentResponseDto
            {
                Status = status.ToString()
            }
        });
    }


    [HttpGet("student/{studentId}")]
    public async Task<IActionResult> GetStudentEnrollments(int studentId)
    {
        var enrollments = await _context.StudentCourses
            .Where(sc => sc.StudentId == studentId)
            .Include(sc => sc.Course)
            .Select(sc => new StudentEnrollmentDto
            {
                CourseId = sc.CouresId,
                CourseName = sc.Course!.Name,
                Status = sc.StudentStatus.ToString()
            })
            .ToListAsync();

        return Ok(new ApiResponse<List<StudentEnrollmentDto>>
        {
            Success = true,
            Data = enrollments
        });
    }


    [HttpPut("admin/update-status")]
    public async Task<IActionResult> UpdateEnrollmentStatus(UpdateEnrollmentStatusDto dto)
    {

        if (!ModelState.IsValid)
        {
            return BadRequest(new ApiResponse<string>
            {
                Success = false,
                Message = "Invalid data"
            });
        }

        var enrollment = await _context.StudentCourses
            .FirstOrDefaultAsync(sc =>
                sc.StudentId == dto.StudentId &&
                sc.CouresId == dto.CourseId);

        if (enrollment == null)
        {
            return NotFound(new ApiResponse<string>
            {
                Success = false,
                Message = "Enrollment not found"
            });
        }

        enrollment.StudentStatus = dto.Status;
        enrollment.CompletedAt = dto.Status == StudentStatus.Completed
            ? enrollment.CompletedAt ?? DateTime.UtcNow
            : null;
        await _context.SaveChangesAsync();

        return Ok(new ApiResponse<string>
        {
            Success = true,
            Message = "Enrollment status updated successfully"
        });
    }
}

