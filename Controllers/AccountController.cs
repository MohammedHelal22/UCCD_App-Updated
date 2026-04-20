using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using UCCD_App.Dto;
using UCCD_App.Models;
using UCCD_App.Repo;
using UCCD_App.Services;

namespace UCCD_App.Controllers;

[Route("api/[controller]")]
[ApiController]
public class AccountController : ControllerBase
{
    private readonly UserManager<ApplicationUser> userManager;
    private readonly IGenericRepo<Student> studentRepo;
    private readonly IConfiguration configuration;

    public AccountController(UserManager<ApplicationUser> userManager,IGenericRepo<Student> studentRepo, IConfiguration configuration)
    {
        this.userManager = userManager;
        this.studentRepo = studentRepo;
        this.configuration = configuration;
    }

    [HttpPost("login")]
    public async Task<ActionResult<UserTokenResponseDto>> Login(LoginDto loginDto)
    {
        ApplicationUser? user = await userManager.FindByEmailAsync(loginDto.Email);

        if (user is not null)
        {
            bool Authentic = await userManager.CheckPasswordAsync(user, loginDto.Password);

            if (Authentic)
                return Ok(new UserTokenResponseDto
                {
                    FullName = user.FullName,
                    Email = loginDto.Email,
                    Token = await TokenService.GenerateTokenAsync(user, userManager, configuration)
                });
        }

        return Unauthorized("Email Or Password May be Wrong");
    }



    [HttpPost("register")]
    public async Task<ActionResult<UserTokenResponseDto>> Register(RegisterDto registerDto)
    {
        bool Exist = await CheckExistEmail(registerDto.Email);
        if (Exist)
            return Conflict("Email Is Already taken");


        ApplicationUser Newuser = new()
        {
            FullName = registerDto.FirstName + " " + registerDto.LastName,
            Email = registerDto.Email,
            UserName = registerDto.Email.Split('@').First(),
            PhoneNumber = registerDto.PhoneNumber,
        };
        var result = await userManager.CreateAsync(Newuser, registerDto.Password);
        await userManager.AddToRoleAsync(Newuser,"partial Registerd");

        if (!result.Succeeded)
            return Conflict("Somthing went wrong");

        return Ok(new UserTokenResponseDto
        {
            FullName = Newuser.FullName,
            Email = Newuser.Email,
            Token = await TokenService.GenerateTokenAsync(Newuser, userManager, configuration)
        });
    }

    [HttpPost("CompleteProfile"),Authorize(Roles = "partial Registerd")]
    public async Task<ActionResult<UserTokenResponseDto>> CompleteProfile(CompleteProfileDto completeProfileDto)
    {
        var email = User.FindFirstValue(ClaimTypes.Email);
        var user = await userManager.FindByEmailAsync(email!);

        user!.Gender= completeProfileDto.Gender;
        user.Faculty= completeProfileDto.Faculty;
        user.NationalID= completeProfileDto.NationalID;
        user.GraduationYear= completeProfileDto.GraduationYear;

        await userManager.AddToRoleAsync(user,"Student");

        await studentRepo.AddAsync(new Student
        {
            Email = user.Email!,
            Faculty = user.Faculty,
            FullName = user.FullName,
            Gender = user.Gender,
            GraduationYear = user.GraduationYear,
            NationalID = user.NationalID,
            Phone = user.PhoneNumber!,
        });

        return Ok(new UserTokenResponseDto
        {
            FullName = user.FullName,
            Email = user.Email!,
            Token = await TokenService.GenerateTokenAsync(user,userManager,configuration)
        });

    }

    [HttpGet("CheckExistEmail")]
    public async Task<bool> CheckExistEmail(string Email)
    {
        // true if Exist
        return await userManager.FindByEmailAsync(Email) is not null;
    }
}
