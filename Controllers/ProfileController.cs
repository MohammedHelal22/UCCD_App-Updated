using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using UCCD_App.Context;
using UCCD_App.Dto;
using UCCD_App.Models;

namespace UCCD_App.Controllers;

[ApiController]
[Route("api/profile")]
[Authorize(Roles = "Student")]
public class ProfileController : ControllerBase
{
    private readonly AppDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;

    public ProfileController(AppDbContext context, UserManager<ApplicationUser> userManager)
    {
        _context = context;
        _userManager = userManager;
    }

    [HttpGet]
    public async Task<IActionResult> GetProfile()
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
            return Unauthorized();

        return Ok(new
        {
            success = true,
            data = new StudentProfileDto
            {
                Id = user.Id,
                Name = user.FullName,
                Email = user.Email ?? ""
            },
            message = "Profile fetched successfully"
        });
    }

    [HttpPut]
    public async Task<IActionResult> UpdateProfile(UpdateStudentProfileDto dto)
    {
        if (!ModelState.IsValid)
            return BadRequest(new { success = false, message = "Invalid profile data" });

        var user = await GetCurrentUserAsync();
        if (user == null)
            return Unauthorized();

        var existingUser = await _userManager.FindByEmailAsync(dto.Email);
        if (existingUser != null && existingUser.Id != user.Id)
            return Conflict(new { success = false, message = "Email is already taken" });

        var currentEmail = user.Email ?? "";

        user.FullName = dto.Name;
        user.Email = dto.Email;

        var result = await _userManager.UpdateAsync(user);
        if (!result.Succeeded)
            return BadRequest(new { success = false, message = "Profile update failed" });

        var student = await _context.Students.FirstOrDefaultAsync(s => s.Email == currentEmail);
        if (student != null)
        {
            student.FullName = dto.Name;
            student.Email = dto.Email;
            await _context.SaveChangesAsync();
        }

        return Ok(new
        {
            success = true,
            message = "Profile updated successfully"
        });
    }

    [HttpGet("details")]
    public async Task<IActionResult> GetProfileDetails()
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
            return Unauthorized();

        var details = await _context.UserProfileDetails
            .AsNoTracking()
            .FirstOrDefaultAsync(upd => upd.UserId == user.Id);

        return Ok(new
        {
            success = true,
            data = new StudentProfileDetailsDto
            {
                Education = details?.Education ?? "",
                Skills = details?.Skills ?? "",
                Interests = details?.Interests ?? "",
                CareerGoal = details?.CareerGoal ?? ""
            }
        });
    }

    [HttpPost("details")]
    public async Task<IActionResult> SaveProfileDetails(StudentProfileDetailsDto dto)
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
            return Unauthorized();

        var details = await _context.UserProfileDetails
            .FirstOrDefaultAsync(upd => upd.UserId == user.Id);

        if (details == null)
        {
            details = new UserProfileDetails
            {
                UserId = user.Id,
                Education = dto.Education,
                Skills = dto.Skills,
                Interests = dto.Interests,
                CareerGoal = dto.CareerGoal
            };

            await _context.UserProfileDetails.AddAsync(details);
        }
        else
        {
            details.Education = dto.Education;
            details.Skills = dto.Skills;
            details.Interests = dto.Interests;
            details.CareerGoal = dto.CareerGoal;
        }

        await _context.SaveChangesAsync();

        return Ok(new
        {
            success = true,
            message = "Profile details saved successfully"
        });
    }

    [HttpGet("completed-courses")]
    public async Task<IActionResult> GetCompletedCourses()
    {
        var user = await GetCurrentUserAsync();
        if (user == null)
            return Unauthorized();

        var student = await _context.Students
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Email == user.Email);

        if (student == null)
        {
            return Ok(new
            {
                success = true,
                data = Array.Empty<CompletedCourseDto>()
            });
        }

        var enrollments = await _context.StudentCourses
            .AsNoTracking()
            .Include(sc => sc.Course)
            .Where(sc => sc.StudentId == student.Id && sc.StudentStatus == StudentStatus.Completed)
            .ToListAsync();

        var data = enrollments.Select(sc => new CompletedCourseDto
        {
            CourseId = sc.CouresId,
            Title = sc.Course?.Name ?? "",
            CompletedAt = sc.CompletedAt.HasValue
                ? DateOnly.FromDateTime(sc.CompletedAt.Value)
                : null
        });

        return Ok(new
        {
            success = true,
            data
        });
    }

    private async Task<ApplicationUser?> GetCurrentUserAsync()
    {
        var userId = User.FindFirstValue(ClaimTypes.NameIdentifier);
        if (string.IsNullOrEmpty(userId))
            return null;

        return await _userManager.FindByIdAsync(userId);
    }
}
