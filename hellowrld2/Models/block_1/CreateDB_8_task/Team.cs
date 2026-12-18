namespace hellowrld2.Models.CreateDB_8_task;

public class Team
{
    public Guid Id { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }

    public Guid? ProjectId { get; set; }
    public Project? Project { get; set; }

    public List<Employee> Employees { get; set; } = new();
}