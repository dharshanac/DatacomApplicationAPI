using DatacomApplicationAPI.DTOs;
using DatacomApplicationAPI.Entities;

namespace DatacomApplicationAPI.Interfaces
{
    public interface IJobApplicationRepository
    {
        Task<int> GetAllCountAsync();
        Task<IEnumerable<JobApplication>> GetAllAsync(int pageNumber, int pageSize);
        Task<JobApplication?> GetByIdAsync(int id);
        Task<JobApplication> AddAsync(JobApplication jobApplication);
        Task<JobApplication> UpdateAsync(JobApplication jobApplication);
        Task<bool> DeleteAsync(int id);
    }
}
