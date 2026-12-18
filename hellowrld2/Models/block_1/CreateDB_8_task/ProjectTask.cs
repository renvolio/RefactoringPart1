namespace hellowrld2.Models.CreateDB_8_task;

public class ProjectTask
{
    public Guid Id { get; set; }
    public string Title { get; set; }
    public string Description { get; set; }
    public DateTime CreateDateTime { get; set; }
    public DateTime DeadlineDateTime { get; set; }
    public TaskStatus? TaskStatus { get; set; }


    public List<Employee> Employees { get; set; } = new();
    public Guid ProjectId { get; set; }
    public Project Project { get; set; }
    public List<AssignedTask> AssignedTasks { get; set; } = new();
}