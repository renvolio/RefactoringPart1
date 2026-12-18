namespace hellowrld2.Models.CreateDB_8_task;

public class AssignedTask
{
    public Guid? ProjectTaskId { get; set; }
    public ProjectTask ProjectTask { get; set; }

    public Guid? EmployeeId { get; set; }
    public Employee? Employee { get; set; }
}