using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs.Commands
{
    public sealed record CreateStudentCommand(string Name, int Age);

    public sealed record RemoveStudentCommand(int StudentId);

    public sealed record UpdateStudentCommand(
        int StudentId,
        string? Name = null,
        int? Age = null);
}
