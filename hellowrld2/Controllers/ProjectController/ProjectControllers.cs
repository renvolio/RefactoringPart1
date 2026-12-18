using hellowrld2.DTOS.Task8.ProgectDTO;
using hellowrld2.Services.CreateDB_Task_8;
using Microsoft.AspNetCore.Mvc;

namespace hellowrld2.Controllers.ProjectController;
[ApiController]
[Route("api/[controller]")]
public class ProjectController : ControllerBase
{
    private readonly IProjectService _projectService;


    public ProjectController(IProjectService projectService)
    {
        _projectService = projectService;
    }
    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProjectGetDTO>>> ProjectGetAll()
    {
       var x = await  _projectService.GetAllProject();
        return Ok(x);
    }
}