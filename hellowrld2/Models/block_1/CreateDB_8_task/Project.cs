namespace hellowrld2.Models.CreateDB_8_task;

public class Project
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public ProjectStatus? ProjectStatus { get; set; }

    public List<Team> Teams { get; set; } = new();
    public Employee? Employee { get; set; }
    public List<ProjectTask> ProjectTasks { get; set; } = new();
}