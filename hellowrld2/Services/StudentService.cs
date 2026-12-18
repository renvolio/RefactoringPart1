using hellowrld2.DBContext;
using hellowrld2.DTOS;
using hellowrld2.Models;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.EntityFrameworkCore;

namespace hellowrld2.Services;

public interface IStudentService
{
    Task<IEnumerable<StudentDTO>> GetAllStudentsAsync();
    Task<StudentIdDTO> AddStudent(StudentCreateDTO studentCreateDto);
    Task<StudentDTO> GetOneStudent(Guid id);
    Task<StudentIdDTO> UpdateOptionalStudent(Guid id, StudentPatchDTO studentPatchDto);
    Task<bool> DeleteStudent(Guid id);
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

    public async Task<StudentIdDTO> AddStudent(StudentCreateDTO studentCreateDto)
    {
        var superStudent = new StudentModel()
        {
            Name = studentCreateDto.Name,
            Surname = studentCreateDto.Surname
        };

        // StudentModel student = new StudentModel();
        // student.Name = studentCreateDto.Name;
        // student.Surname = studentCreateDto.Surname;

        _context.Students.Add(superStudent);
        await _context.SaveChangesAsync();


        var studentIdDto = new StudentIdDTO()
        {
            Id = superStudent.Id
        };
        return studentIdDto;
    }


    public async Task<StudentDTO> GetOneStudent(Guid id)
    {
        var oneStudentModel = await _context.Students.FirstOrDefaultAsync(student => student.Id == id);
        if (oneStudentModel == null)
        {
            return null;
        }

        var oneStudentDto = new StudentDTO()
        {
            Id = oneStudentModel.Id,
            Name = oneStudentModel.Name,
            Surname = oneStudentModel.Surname
        };
        return oneStudentDto;
    }

    public async Task<StudentIdDTO> UpdateOptionalStudent(Guid id, StudentPatchDTO studentPatchDto)
    {
        var studentModel = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
        var x = string.IsNullOrWhiteSpace(studentPatchDto.Name);

        if (studentModel == null) // он по айди просто не нашёл такой объект и он НУЛ
        {
            return null;
        }

        if (!string.IsNullOrWhiteSpace(studentPatchDto.Name))
        {
            studentModel.Name = studentPatchDto.Name;
        }

        if (!string.IsNullOrWhiteSpace(studentPatchDto.Surname))
        {
            studentModel.Surname = studentPatchDto.Surname;
        }

        await _context.SaveChangesAsync();
        var studentIdDto = new StudentIdDTO()
        {
            Id = studentModel.Id
        };
        return studentIdDto;
    }

    public async Task<bool> DeleteStudent(Guid id)
    {
        var studentDelete = await _context.Students.FirstOrDefaultAsync(x => x.Id == id);
        if (studentDelete == null)
        {
            return false;
        }

        _context.Students.Remove(studentDelete);
        await _context.SaveChangesAsync();
        return true;
    }
}