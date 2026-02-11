using DAL.Context;
using DAL.Repositories.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL.Repositories.Implementation
{
    public sealed class StudentRepository(LibraryContext context) : IStudentRepository
    {
        public async Task AddAsync(Student entity, CancellationToken ct = default) => await context.AddAsync(entity, ct);

        public async Task<Student?> GetByIdAsync(int id, CancellationToken ct = default)
            => await context.Students
                    .Include(s => s.Teacher)
                    .FirstOrDefaultAsync(s => s.Id == id, ct);

        public async Task<List<Student>> GetAllAsync(CancellationToken ct = default)
            => await context.Students
                .Include(s => s.Teacher)
                .OrderBy(s => s.Id)
                .ToListAsync(ct);

        public async Task RemoveAsync(Student entity, CancellationToken ct = default) => context.Remove(entity);
    }
}
