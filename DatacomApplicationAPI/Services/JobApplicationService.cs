using DatacomApplicationAPI.Entities;
using DatacomApplicationAPI.Interfaces;

namespace DatacomApplicationAPI.Services
{
    public class JobApplicationService : IJobApplicationService
    {
        private readonly IJobApplicationRepository _repository;

        public JobApplicationService(IJobApplicationRepository repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<JobApplication>> GetAllAsync(int pageNumber, int pageSize)
        {
            return await _repository.GetAllAsync(pageNumber, pageSize);
        }

        public async Task<int> CountAllAsync()
        {
            return await _repository.GetAllCountAsync();
        }

        public async Task<JobApplication?> GetByIdAsync(int id)
        {
            return await _repository.GetByIdAsync(id);
        }

        public async Task<JobApplication> CreateAsync(JobApplication jobApplication)
        {
            return await _repository.AddAsync(jobApplication);
        }

        public async Task<JobApplication?> UpdateAsync(int id, JobApplication jobApplication)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return null;

            existing.CompanyName = jobApplication.CompanyName;
            existing.Position = jobApplication.Position;
            existing.Status = jobApplication.Status;
            existing.DateApplied = jobApplication.DateApplied;

            return await _repository.UpdateAsync(existing);
        }

        public async Task<bool> DeleteAsync(int id)
        {
            return await _repository.DeleteAsync(id);
        }

        public async Task<bool> UpdateStatusAsync(int id, string status)
        {
            var existing = await _repository.GetByIdAsync(id);
            if (existing == null) return false;

            existing.Status = status;
            await _repository.UpdateAsync(existing);
            return true;
        }
    }
}
