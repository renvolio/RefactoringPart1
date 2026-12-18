using hellowrld2.DTOS;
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
    //
    // [HttpGet]
    // public IActionResult GET()
    //
    // {
    //     return Ok("Добро");
    // }
    //
    // [HttpGet("index")]
    // public void Index()
    // {
    //     Response.StatusCode = 401;
    //     Response.WriteAsync("Не получилось в этот раз");
    // }


    [HttpGet]
    public async Task<ActionResult<IEnumerable<StudentDTO>>> GetStudents()
    {
        var students = await _studentService.GetAllStudentsAsync();
        return Ok(students);
    }

    [HttpPost]
    public async Task<ActionResult<StudentIdDTO>> AddStudent(StudentCreateDTO studentCreateDto)
    {
        // if (studentCreateDto == null)
        // {
        //     return BadRequest();
        // }
        //

        var studentIdDto = await _studentService.AddStudent(studentCreateDto);

        return Ok(studentIdDto);
    }

    [HttpGet("{id}")]
    public async Task<ActionResult<StudentDTO>> GetStudent(Guid id)
    {
        var x = await _studentService.GetOneStudent(id);
        if (x == null)
        {
            return NotFound();
        }

        return Ok(x);
    }

    [HttpPatch("{id}")]
    public async Task<ActionResult<StudentIdDTO>> UpdateOptionalStudent(Guid id, StudentPatchDTO studentPatchDto)
    {
        var studentIdDto = await _studentService.UpdateOptionalStudent(id, studentPatchDto);
        if (studentIdDto == null)
        {
            return NotFound();
        }

        return studentIdDto;
    }

    [HttpDelete("{id}")]
    public async Task<ActionResult> DeleteStudentById(Guid id)
    {
        var x = await _studentService.DeleteStudent(id);
        if (x)
        {
            return Ok();
        }
        else return NotFound();
    }
}