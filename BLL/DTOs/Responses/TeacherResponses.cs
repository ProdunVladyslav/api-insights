using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BLL.DTOs.Responses
{
    public sealed record TeacherResponse(int Id, string Name, string Subject, IReadOnlyList<StudentResponse> Students);
}
