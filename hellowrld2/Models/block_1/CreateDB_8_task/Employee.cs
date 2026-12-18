namespace hellowrld2.Models.CreateDB_8_task;

public class Employee
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public string? Email { get; set; }
    public DateTime Birthday { get; set; }
    public StackType? StackType { get; set; }
    
    
    //  id  команды
    // и навигационное свойство - всегда НУЛУБЛ
    public Guid? TeamId { get; set; }
    public Team? Team { get; set; }
    
    // без каскада, дело тут в нулбл айди.
    public Guid? ProjectManagerId { get; set; }
    public Project? ProjectManager { get; set; }

    public List<AssignedTask> AssignedTasks { get; set; } = new();
    public List<ProjectTask> ProjectTasks { get; set; } = new();
}