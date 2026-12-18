using hellowrld2.DBContext;
using hellowrld2.DTOS.Task8.ProgectDTO;
using hellowrld2.DTOS.Task8.ProjectManager;
using hellowrld2.DTOS.Task8.TeamDTO;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Services.CreateDB_Task_8;

public interface IProjectService
{
    Task<IEnumerable<ProjectGetDTO>> GetAllProject();
}

public class ProjectService : IProjectService
{
    private readonly Context _context;

    public ProjectService(Context context)
    {
        _context = context;
    }

    public async Task<IEnumerable<ProjectGetDTO>> GetAllProject()
    {
        var x = await _context.Projects
            .Include(p => p.Teams)
            .Include(p => p.Employee)
            .ToListAsync();
        var projectDTOs = x.Select(p => new ProjectGetDTO
        {
            Id = p.Id,
            Name = p.Name,
            Description = p.Description,
            ProjectStatus = p.ProjectStatus,
            ProjectManagerShortDto = new ProjectManagerShortDTO
            {
                Id = p.Employee.Id,
                Name = p.Employee.Name,
                Surname = p.Employee.Surname
            },
            TeamShortDtos = p.Teams.Select(t => new TeamShortDTO
            {
                Id = t.Id,
                Description = t.Description,
                Name = t.Name
                
            }).ToList()
        });
        return projectDTOs;
    }
}