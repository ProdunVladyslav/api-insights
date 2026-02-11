using AppInsign.DTOs.Requests;
using BLL.DTOs.Commands;
using BLL.DTOs.Responses;
using BLL.DTOs.Results;
using BLL.Services;
using DAL.Repositories.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace API.Controllers;

[ApiController]
[Route("api/students")]
public sealed class StudentsController(StudentService studentService, IStudentRepository studentRepo) : ControllerBase
{
    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateStudentRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var cmd = new CreateStudentCommand(request.Name, request.Age);
        Result<int> result = await studentService.CreateAsync(cmd, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return CreatedAtAction(nameof(GetById), new { id = result.Value }, new { id = result.Value });
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id, CancellationToken ct)
    {
        var result = await studentService.GetByIdAsync(id, ct);
        if (!result.IsSuccess)
            return NotFound(new { code = result.Error!.Code, message = result.Error.Message });

        return Ok(result.Value);
    }

    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken ct)
    {
        var result = await studentService.GetAllAsync(ct);
        return Ok(result.Value);
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update([FromRoute] int id, [FromBody] UpdateStudentRequest request, CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return ValidationProblem(ModelState);

        var cmd = new UpdateStudentCommand(
            StudentId: id,
            Name: request.Name,
            Age: request.Age);

        Result result = await studentService.UpdateAsync(cmd, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return NoContent();
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete([FromRoute] int id, CancellationToken ct)
    {
        var cmd = new RemoveStudentCommand(id);
        Result result = await studentService.RemoveAsync(cmd, ct);

        if (!result.IsSuccess)
            return MapError(result.Error!);

        return NoContent();
    }

    // Helper method to map errors to appropriate HTTP responses
    private IActionResult MapError(Error error)
    {
        return error.Code switch
        {
            "student.not_found" => NotFound(new { code = error.Code, message = error.Message }),

            "student.creation_failed" => BadRequest(new { code = error.Code, message = error.Message }),
            "student.update_failed" => BadRequest(new { code = error.Code, message = error.Message }),

            "student.no_changes" => BadRequest(new { code = error.Code, message = error.Message }),

            _ => BadRequest(new { code = error.Code, message = error.Message })
        };
    }
}
