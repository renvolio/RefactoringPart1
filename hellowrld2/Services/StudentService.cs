using hellowrld2.DTOS;
using hellowrld2.Models;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Services;


public interface IStudentService
{
    Task<IEnumerable<StudentDTO>> GetAllStudentsAsync();
}
public class StudentService : IStudentService
{
    private readonly Context _context;
    
    public StudentService(Context context)
    {
        _context = context;
    }

    public async Task<IEnumerable<StudentDTO>> GetAllStudentsAsync()
    {
        var studentBd = await _context.Students.ToListAsync();
        var studentDtos = studentBd.Select(student => new StudentDTO
        {
            Id = student.Id,
            Name = student.Name,
            Surname = student.Surname
            
        });
        return studentDtos;
    }
}