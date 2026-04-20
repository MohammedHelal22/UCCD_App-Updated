using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using UCCD_App.Dto;
using UCCD_App.Models;
using UCCD_App.Repo;

namespace UCCD_App.Controllers;

[Route("api/[controller]")]
[ApiController]
public class StudentsController : ControllerBase
{
    private readonly IGenericRepo<Student> studentdRepo;

    public StudentsController(IGenericRepo<Student> studentdRepo)
    {
        this.studentdRepo = studentdRepo;
    }
    [HttpGet, Authorize(Roles = "Admin")]
    public async Task<ActionResult<Student>> GetAll()
    {
        return Ok(await studentdRepo.GetAllAsync());
    }
}

