using BLL.DTOs.Commands;
using BLL.DTOs.Responses;
using BLL.DTOs.Results;
using DAL.Repositories.Interfaces;
using Domain;
using System.ComponentModel.DataAnnotations;

namespace BLL.Services;

public sealed class TeacherService(
    ITeacherRepository teacherRepo,
    IStudentRepository studentRepo,
    IUnitOfWork uow)
{
    public async Task<Result<int>> CreateAsync(CreateTeacherCommand cmd, CancellationToken ct = default)
    {
        Teacher teacher;

        try 
        {
            teacher = Teacher.Create(cmd.Name, cmd.Subject);
        }
        catch (ValidationException ex)
        {
            return Result<int>.Fail("teacher.creation_failed", ex.Message);
        }

        await teacherRepo.AddAsync(teacher, ct);
        await uow.SaveChangesAsync(ct);

        return Result<int>.Ok(teacher.Id);
    }

    public async Task<Result> RemoveAsync(RemoveTeacherCommand cmd, CancellationToken ct = default)
    {
        var teacher = await teacherRepo.GetByIdAsync(cmd.TeacherId, ct);
        if (teacher is null)
            return Result.Fail("teacher.not_found", $"Teacher with id {cmd.TeacherId} not found.");

        if (teacher.Students.Any())
            return Result.Fail("teacher.has_students", "Cannot remove teacher with assigned students.");

        await teacherRepo.RemoveAsync(teacher, ct);
        await uow.SaveChangesAsync(ct);

        return Result.Ok();
    }

    public async Task<Result<TeacherResponse>> GetByIdAsync(int teacherId, CancellationToken ct = default)
    {
        var teacher = await teacherRepo.GetByIdAsync(teacherId, ct);
        if (teacher is null)
            return Result<TeacherResponse>.Fail("teacher.not_found", $"Teacher with id {teacherId} not found.");

        var teacherResponse = new TeacherResponse
        (
            Id: teacher.Id,
            Name: teacher.Name,
            Subject: teacher.Subject,
            Students: teacher.Students.Select(s => new StudentResponse
            (
                s.Id,
                s.Name,
                s.Age,
                s.TeacherId
            )).ToList()
        );

        return Result<TeacherResponse>.Ok(teacherResponse);
    }

    public async Task<Result<IReadOnlyList<TeacherResponse>>> GetAllAsync(CancellationToken ct = default)
    {
        var teachers = await teacherRepo.GetAllAsync(ct);

        var response = teachers.Select(teacher => new TeacherResponse
        (
            Id: teacher.Id,
            Name: teacher.Name,
            Subject: teacher.Subject,
            Students: teacher.Students.Select(s => new StudentResponse
            (
                s.Id,
                s.Name,
                s.Age,
                s.TeacherId
            )).ToList()
        )).ToList();

        return Result<IReadOnlyList<TeacherResponse>>.Ok(response);
    }

    public async Task<Result> UpdateAsync(UpdateTeacherCommand cmd, CancellationToken ct = default)
    {
        var teacher = await teacherRepo.GetByIdAsync(cmd.TeacherId, ct);
        if (teacher is null)
            return Result.Fail("teacher.not_found", $"Teacher with id {cmd.TeacherId} not found.");

        if (cmd.Name is null && cmd.Subject is null)
            return Result.Fail("teacher.no_changes", "No fields provided to update.");

        try
        {
            if (cmd.Name is not null) teacher.UpdateName(cmd.Name);
            if (cmd.Subject is not null) teacher.UpdateSubject(cmd.Subject);
        }
        catch (ValidationException ex)
        {
            return Result.Fail("teacher.update_failed", ex.Message);
        }

        await uow.SaveChangesAsync(ct);

        return Result.Ok();
    }

    public async Task<Result> AddStudentAsync(AddStudentToTeacherCommand cmd, CancellationToken ct = default)
    {
        var teacher = await teacherRepo.GetByIdAsync(cmd.TeacherId, ct);
        if (teacher is null)
            return Result.Fail("teacher.not_found", $"Teacher with id {cmd.TeacherId} not found.");

        var student = await studentRepo.GetByIdAsync(cmd.StudentId, ct);
        if (student is null)
            return Result.Fail("student.not_found", $"Student with id {cmd.StudentId} not found.");

        if (student.TeacherId == cmd.TeacherId)
            return Result.Ok();

        if (student.TeacherId is not null)
            return Result.Fail("student.already_assigned", "Student is already assigned to another teacher.");

        if (!teacher.Students.Any(s => s.Id == student.Id))
            teacher.AddStudent(student);

        await uow.SaveChangesAsync(ct);

        return Result.Ok();
    }

    public async Task<Result> RemoveStudentAsync(RemoveStudentFromTeacherCommand cmd, CancellationToken ct = default)
    {
        var teacher = await teacherRepo.GetByIdAsync(cmd.TeacherId, ct);
        if (teacher is null)
            return Result.Fail("teacher.not_found", $"Teacher with id {cmd.TeacherId} not found.");

        var student = await studentRepo.GetByIdAsync(cmd.StudentId, ct);
        if (student is null)
            return Result.Fail("student.not_found", $"Student with id {cmd.StudentId} not found.");

        if (student.TeacherId != cmd.TeacherId)
            return Result.Fail("student.not_assigned", "Student is not assigned to this teacher.");

        teacher.RemoveStudent(student);
        await uow.SaveChangesAsync(ct);

        return Result.Ok();
    }
}
