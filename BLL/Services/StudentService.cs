using BLL.DTOs.Commands;
using BLL.DTOs.Responses;
using BLL.DTOs.Results;
using DAL.Repositories.Interfaces;
using Domain;
using System.ComponentModel.DataAnnotations;

namespace BLL.Services;

public sealed class StudentService(
    IStudentRepository studentRepo,
    IUnitOfWork uow)
{
    public async Task<Result<int>> CreateAsync(CreateStudentCommand cmd, CancellationToken ct = default)
    {
        Student student;

        try
        {
            student = Student.Create(cmd.Name, cmd.Age);
        }
        catch (ValidationException ex)
        {
            return Result<int>.Fail("student.creation_failed", ex.Message);
        }

        await studentRepo.AddAsync(student, ct);
        await uow.SaveChangesAsync(ct);

        return Result<int>.Ok(student.Id);
    }

    public async Task<Result<StudentResponse>> GetByIdAsync(int studentId, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByIdAsync(studentId, ct);
        if (student is null)
            return Result<StudentResponse>.Fail("student.not_found", $"Student with id {studentId} not found.");

        return Result<StudentResponse>.Ok(ToResponse(student));
    }

    public async Task<Result<IReadOnlyList<StudentResponse>>> GetAllAsync(CancellationToken ct = default)
    {
        var students = await studentRepo.GetAllAsync(ct);

        var dto = students.Select(ToResponse).ToList().AsReadOnly();

        return Result<IReadOnlyList<StudentResponse>>.Ok(dto);
    }

    public async Task<Result> RemoveAsync(RemoveStudentCommand cmd, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByIdAsync(cmd.StudentId, ct);
        if (student is null)
            return Result.Fail("student.not_found", $"Student with id {cmd.StudentId} not found.");

        await studentRepo.RemoveAsync(student, ct);
        await uow.SaveChangesAsync(ct);

        return Result.Ok();
    }

    public async Task<Result> UpdateAsync(UpdateStudentCommand cmd, CancellationToken ct = default)
    {
        var student = await studentRepo.GetByIdAsync(cmd.StudentId, ct);
        if (student is null)
            return Result.Fail("student.not_found", $"Student with id {cmd.StudentId} not found.");

        if (cmd.Name is null && !cmd.Age.HasValue)
            return Result.Fail("student.no_changes", "No fields provided to update.");

        try
        {
            if (cmd.Name is not null) student.UpdateName(cmd.Name);
            if (cmd.Age.HasValue) student.UpdateAge(cmd.Age.Value);
        }
        catch (ValidationException ex)
        {
            return Result.Fail("student.update_failed", ex.Message);
        }

        await uow.SaveChangesAsync(ct);

        return Result.Ok();
    }

    private static StudentResponse ToResponse(Student s)
        => new(s.Id, s.Name, s.Age, s.TeacherId);
}
