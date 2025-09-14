using DatacomApplicationAPI.DTOs;
using DatacomApplicationAPI.Entities;

namespace DatacomApplicationAPI.Interfaces
{
    public interface IJobApplicationService
    {
        Task<IEnumerable<JobApplication>> GetAllAsync(int pageNumber, int pageSize);
        Task<int> CountAllAsync();
        Task<JobApplication?> GetByIdAsync(int id);
        Task<JobApplication> CreateAsync(JobApplication jobApplication);
        Task<JobApplication?> UpdateAsync(int id, JobApplication jobApplication);
        Task<bool> DeleteAsync(int id);
        Task<bool> UpdateStatusAsync(int id, string status);
    }
}