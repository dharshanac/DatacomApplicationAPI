using DatacomApplicationAPI.Data;
using DatacomApplicationAPI.Entities;
using DatacomApplicationAPI.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace DatacomApplicationAPI.Repositories
{
    public class JobApplicationRepository : IJobApplicationRepository
    {
        private readonly ApplicationDbContext _context;

        public JobApplicationRepository(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<int> GetAllCountAsync()
        {
            return await _context.JobApplications.CountAsync();
        }

        public async Task<IEnumerable<JobApplication>> GetAllAsync(int pageNumber, int pageSize)
        {
            return await _context.JobApplications
                .OrderByDescending(j => j.DateApplied)
                .Skip((pageNumber - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync();
        }

        public async Task<JobApplication?> GetByIdAsync(int id)
        {
            return await _context.JobApplications.FindAsync(id);
        }

        public async Task<JobApplication> AddAsync(JobApplication jobApplication)
        {
            _context.JobApplications.Add(jobApplication);
            await _context.SaveChangesAsync();
            return jobApplication;
        }

        public async Task<JobApplication> UpdateAsync(JobApplication jobApplication)
        {
            _context.JobApplications.Update(jobApplication);
            await _context.SaveChangesAsync();
            return jobApplication;
        }

        public async Task<bool> DeleteAsync(int id)
        {
            var existing = await _context.JobApplications.FindAsync(id);
            if (existing == null) return false;

            _context.JobApplications.Remove(existing);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
