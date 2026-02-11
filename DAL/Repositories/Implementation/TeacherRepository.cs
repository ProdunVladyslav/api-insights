using DAL.Context;
using DAL.Repositories.Interfaces;
using Domain;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Microsoft.AspNetCore.Hosting.Internal.HostingApplication;

namespace DAL.Repositories.Implementation
{
    public sealed class TeacherRepository(LibraryContext context) : ITeacherRepository
    {
        public async Task AddAsync(Teacher entity, CancellationToken ct = default) => await context.AddAsync(entity, ct);

        public async Task<Teacher?> GetByIdAsync(int id, CancellationToken ct = default)
            => await context.Teachers
                    .Include(s => s.Students)
                    .FirstOrDefaultAsync(s => s.Id == id, ct);

        public async Task<List<Teacher>> GetAllAsync(CancellationToken ct = default)
            => await context.Teachers
                    .Include(s => s.Students)
                    .OrderBy(s => s.Id)
                    .ToListAsync(ct);

        public async Task RemoveAsync(Teacher entity, CancellationToken ct = default) => context.Remove(entity);

    }
}
