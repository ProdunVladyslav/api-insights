using AppInsign.DTOs.Requests;
using BLL.DTOs.Commands;
using BLL.DTOs.Results;
using BLL.Services;
using Domain;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/teachers")]
public sealed class TeachersController(TeacherService teacherService) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTeacherRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var cmd = new CreateTeacherCommand(request.Name, request.Subject);
        var result = await teacherService.CreateAsync(cmd, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, new { id = result.Value });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById([FromRoute] int id, CancellationToken ct)
    {
        var result = await teacherService.GetByIdAsync(id, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await teacherService.GetAllAsync(ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return Ok(result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateTeacherRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var cmd = new UpdateTeacherCommand(
            TeacherId: id,
            Name: request.Name,
            Subject: request.Subject);

        var result = await teacherService.UpdateAsync(cmd, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        var cmd = new RemoveTeacherCommand(id);
        var result = await teacherService.RemoveAsync(cmd, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return NoContent();
    }

    [HttpPost("{id:int}/students")]
    public async Task<IActionResult> AddStudent([FromRoute] int id, [FromBody] AddStudentRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var cmd = new AddStudentToTeacherCommand(TeacherId: id, StudentId: request.StudentId);
        var result = await teacherService.AddStudentAsync(cmd, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return NoContent();
    }

    [HttpDelete("{id:int}/students/{studentId:int}")]
    public async Task<IActionResult> RemoveStudent([FromRoute] int id, [FromRoute] int studentId, CancellationToken ct)
    {
        var cmd = new RemoveStudentFromTeacherCommand(TeacherId: id, StudentId: studentId);
        var result = await teacherService.RemoveStudentAsync(cmd, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return NoContent();
    }

    // Helper method to map errors to appropriate HTTP responses
    private IActionResult MapError(Error error)
    {
        return error.Code switch
        {
            // Teacher errors
            "teacher.not_found" => NotFound(new { code = error.Code, message = error.Message }),
            "teacher.has_students" => Conflict(new { code = error.Code, message = error.Message }),
            "teacher.no_changes" => BadRequest(new { code = error.Code, message = error.Message }),
            "teacher.creation_failed" => BadRequest(new { code = error.Code, message = error.Message }),
            "teacher.update_failed" => BadRequest(new { code = error.Code, message = error.Message }),

            // Student errors 
            "student.not_found" => NotFound(new { code = error.Code, message = error.Message }),
            "student.already_assigned" => Conflict(new { code = error.Code, message = error.Message }),
            "student.not_assigned" => Conflict(new { code = error.Code, message = error.Message }),

            _ => BadRequest(new { code = error.Code, message = error.Message })
        };
    }
}
