using System;
using System.Linq;
using System.Threading.Tasks;
using DatacomApplicationAPI.Data;
using DatacomApplicationAPI.Entities;
using DatacomApplicationAPI.Repositories;
using Microsoft.EntityFrameworkCore;
using Xunit;

namespace DatacomApplicationAPI.Tests.Repositories
{
    public class JobApplicationRepositoryTests : IDisposable
    {
        private readonly ApplicationDbContext _context;
        private readonly JobApplicationRepository _repository;

        public JobApplicationRepositoryTests()
        {
            var options = new DbContextOptionsBuilder<ApplicationDbContext>()
                .UseInMemoryDatabase(databaseName: Guid.NewGuid().ToString())
                .Options;

            _context = new ApplicationDbContext(options);
            _repository = new JobApplicationRepository(_context);
        }

        public void Dispose()
        {
            _context.Dispose();
        }

        [Fact]
        public async Task AddAsync_AssignsId_AndPersists()
        {
            var app = new JobApplication { CompanyName = "Amazon", Position = "BE", Status = "Applied", DateApplied = DateTime.UtcNow };

            var created = await _repository.AddAsync(app);

            Assert.True(created.Id > 0);
            Assert.Equal(1, _context.JobApplications.Count());
        }

        [Fact]
        public async Task CountAsync_ReturnsCorrectTotal()
        {
            _context.JobApplications.AddRange(
                new JobApplication { CompanyName = "A", Position = "x", Status = "s", DateApplied = DateTime.UtcNow },
                new JobApplication { CompanyName = "B", Position = "y", Status = "s", DateApplied = DateTime.UtcNow }
            );
            _context.SaveChanges();

            var count = await _repository.GetAllCountAsync();

            Assert.Equal(2, count);
        }

        [Fact]
        public async Task GetPagedAsync_ReturnsCorrectPage()
        {
            for (int i = 1; i <= 12; i++)
            {
                _context.JobApplications.Add(new JobApplication
                {
                    CompanyName = $"C{i}",
                    Position = $"P{i}",
                    Status = "Applied",
                    DateApplied = DateTime.UtcNow.AddDays(-i)
                });
            }
            _context.SaveChanges();

            var page1 = await _repository.GetAllAsync(1, 5);
            var page2 = await _repository.GetAllAsync(2, 5);
            var page3 = await _repository.GetAllAsync(3, 5);

            Assert.Equal(5, page1.Count());
            Assert.Equal(5, page2.Count());
            Assert.Equal(2, page3.Count());
        }

        [Fact]
        public async Task UpdateAsync_UpdatesExisting()
        {
            var app = new JobApplication { CompanyName = "Old", Position = "OldPos", Status = "Applied", DateApplied = DateTime.UtcNow };
            _context.JobApplications.Add(app);
            _context.SaveChanges();

            app.CompanyName = "New";
            app.Position = "NewPos";

            var updated = await _repository.UpdateAsync(app);

            Assert.Equal("New", updated.CompanyName);
            var fromDb = await _context.JobApplications.FindAsync(app.Id);
            Assert.Equal("NewPos", fromDb.Position);
        }

        [Fact]
        public async Task DeleteAsync_Removes_WhenExists()
        {
            var app = new JobApplication { CompanyName = "ToDelete", Position = "p", Status = "Applied", DateApplied = DateTime.UtcNow };
            _context.JobApplications.Add(app);
            _context.SaveChanges();

            var deleted = await _repository.DeleteAsync(app.Id);

            Assert.True(deleted);
            Assert.Empty(_context.JobApplications);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenMissing()
        {
            var deleted = await _repository.DeleteAsync(12345);

            Assert.False(deleted);
        }
    }
}