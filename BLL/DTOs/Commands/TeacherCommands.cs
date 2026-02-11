using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs.Commands
{
    public sealed record CreateTeacherCommand(string Name, string Subject);

    public sealed record RemoveTeacherCommand(int TeacherId);

    public sealed record UpdateTeacherCommand(
        int TeacherId,
        string? Name = null,
        string? Subject = null);

    public sealed record AddStudentToTeacherCommand(int TeacherId, int StudentId);

    public sealed record RemoveStudentFromTeacherCommand(int TeacherId, int StudentId);

}
