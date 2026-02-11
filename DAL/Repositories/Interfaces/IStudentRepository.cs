using Domain;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Interfaces
{
    public interface IStudentRepository : IRepository<Student, int>
    {
        Task<List<Student>> GetAllAsync(CancellationToken ct = default);
    }
}
