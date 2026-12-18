using hellowrld2.DTOS;
using hellowrld2.Models;
using hellowrld2.Models.CreateDB_8_task;
using Microsoft.EntityFrameworkCore;
using TaskStatus = hellowrld2.Models.CreateDB_8_task.TaskStatus;

namespace hellowrld2.DBContext;

public class Context : DbContext
{
    public Context(DbContextOptions<Context> options)
        : base(options)
    {
    }

    public DbSet<StudentModel> Students { get; set; } = null!;
    public DbSet<ProjectTask> ProjectTasks { get; set; } = null!;
    public DbSet<Employee> Employees { get; set; } = null!;
    public DbSet<Project> Projects { get; set; } = null!;
    public DbSet<Team> Teams { get; set; } = null!;
    // public DbSet<AssignedTask> AssignedTasks { get; set; } = null!;

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<ProjectTask>()
            .HasMany(c => c.Employees)
            .WithMany(p => p.ProjectTasks)
            .UsingEntity<AssignedTask>(j => j
                    .HasOne(xy => xy.Employee)
                    .WithMany(y => y.AssignedTasks)
                    .HasForeignKey(xy => xy.EmployeeId),
                j => j
                    .HasOne(xy => xy.ProjectTask)
                    .WithMany(x => x.AssignedTasks)
                    .HasForeignKey(xy => xy.ProjectTaskId),
                j =>
                {
                    j.HasKey(y => new { y.ProjectTaskId, y.EmployeeId });
                    j.ToTable("AssignedTask");
                });


        modelBuilder.Entity<Project>()
            .HasData(new Project
            {
                Id = Guid.Parse("e498f27a-644d-49f0-b5c8-c3b407353b38"),
                Name = "HitsFlow",
                Description = "Сервис прослушивание музыки",
                ProjectStatus = ProjectStatus.InProgress
            });

        modelBuilder.Entity<Team>()
            .HasData(new Team
            {
                Id = Guid.Parse("549376a4-36ce-40b6-9637-253b1905f24b"),
                Name = "Jija team",
                Description = "Разрабатываем всё",
                ProjectId = Guid.Parse("e498f27a-644d-49f0-b5c8-c3b407353b38")
            });
        modelBuilder.Entity<Employee>()
            .HasData(new Employee[]
            {
                new Employee
                {
                    Id = Guid.Parse("9453cd0e-f44c-40df-b04a-a41d46237cf5"),
                    Name = "Борис",
                    Surname = "Вялов",
                    Birthday = DateTime.Parse("1989-05-24T00:00:00.000Z").ToUniversalTime(),
                    ProjectManagerId = Guid.Parse("e498f27a-644d-49f0-b5c8-c3b407353b38")
                },

                new Employee
                {
                    Id = Guid.Parse("838055b9-6508-4097-9696-280281707503"),
                    Name = "Артём",
                    Surname = "Крестов",
                    Birthday = DateTime.Parse("1998-08-20T00:00:00.000Z").ToUniversalTime(),
                    StackType = StackType.Backend,
                    Email = "artem@gmail.com",
                    TeamId = Guid.Parse("549376a4-36ce-40b6-9637-253b1905f24b")
                },
                new Employee
                {
                    Id = Guid.Parse("19852497-e1ec-4105-aa95-ddc899445fc6"),
                    Name = "Екатерина",
                    Surname = "Рофимова",
                    Birthday = DateTime.Parse("2000-01-03T00:00:00.000Z").ToUniversalTime(),
                    StackType = StackType.Frontend,
                    Email = "eee@mail.com",
                    TeamId = Guid.Parse("549376a4-36ce-40b6-9637-253b1905f24b")
                }
            });
        modelBuilder.Entity<ProjectTask>()
            .HasData(new ProjectTask
            {
                Id = Guid.Parse("d8c48938-68b9-4c13-bf74-4fc56e734f03"),
                Title = "Крутая фича",
                Description = "Фишечная",

                CreateDateTime = DateTime.Parse("2025-01-23T00:00:00.000Z").ToUniversalTime(),
                DeadlineDateTime = DateTime.Parse("2025-02-02T00:00:00.000Z").ToUniversalTime(),
                ProjectId = Guid.Parse("e498f27a-644d-49f0-b5c8-c3b407353b38"),
                TaskStatus = TaskStatus.Created
            });

        modelBuilder.Entity<AssignedTask>()
            .HasData(new AssignedTask
                {
                    EmployeeId = Guid.Parse("19852497-e1ec-4105-aa95-ddc899445fc6"),
                    ProjectTaskId = Guid.Parse("d8c48938-68b9-4c13-bf74-4fc56e734f03"),
                }
            );
    }
}