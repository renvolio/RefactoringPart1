using hellowrld2.DTOS.Task8.ProjectManager;
using hellowrld2.Models.CreateDB_8_task;
using hellowrld2.DTOS.Task8.TeamDTO;

namespace hellowrld2.DTOS.Task8.ProgectDTO;

public class ProjectGetDTO
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public ProjectStatus? ProjectStatus { get; set; }

    
    public List<TeamShortDTO>  TeamShortDtos { get; set; }
    
    public ProjectManagerShortDTO ProjectManagerShortDto { get; set; }
}