using hellowrld2.Services;
using Microsoft.AspNetCore.Mvc;

namespace hellowrld2.Controllers.StudentController;

[ApiController]
[Route("api/[controller]")]
public class StudentController : ControllerBase
{
    private readonly IStudentService _studentService;

    public StudentController(IStudentService studentService)
    {
        _studentService = studentService;
    }

    [HttpGet]
    public IActionResult GET()

    {
        return Ok();
    }
}

// [HttpGet]
// public Task<> GetStudent()
// {
// }