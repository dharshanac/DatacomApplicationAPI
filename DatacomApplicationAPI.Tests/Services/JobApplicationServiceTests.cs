using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using DatacomApplicationAPI.Entities;
using DatacomApplicationAPI.Interfaces;
using DatacomApplicationAPI.Services;
using Moq;
using Xunit;

namespace DatacomApplicationAPI.Tests.Services
{
    public class JobApplicationServiceTests
    {
        private readonly Mock<IJobApplicationRepository> _repoMock;
        private readonly JobApplicationService _service;

        public JobApplicationServiceTests()
        {
            _repoMock = new Mock<IJobApplicationRepository>();
            _service = new JobApplicationService(_repoMock.Object);
        }

        [Fact]
        public async Task GetPagedAsync_DelegatesToRepository()
        {
            var pageNumber = 2;
            var pageSize = 3;
            var list = new List<JobApplication> { new JobApplication { Id = 1 } };

            _repoMock.Setup(r => r.GetAllAsync(pageNumber, pageSize)).ReturnsAsync(list);

            var result = await _service.GetAllAsync(pageNumber, pageSize);

            Assert.Equal(list, result);
            _repoMock.Verify(r => r.GetAllAsync(pageNumber, pageSize), Times.Once);
        }

        [Fact]
        public async Task CountAsync_ReturnsRepositoryCount()
        {
            _repoMock.Setup(r => r.GetAllCountAsync()).ReturnsAsync(7);

            var count = await _service.CountAllAsync();

            Assert.Equal(7, count);
        }

        [Fact]
        public async Task AddAsync_CallsRepositoryAdd()
        {
            var app = new JobApplication { CompanyName = "X" };
            _repoMock.Setup(r => r.AddAsync(app)).ReturnsAsync(app);

            var created = await _service.CreateAsync(app);

            Assert.Equal("X", created.CompanyName);
            _repoMock.Verify(r => r.AddAsync(app), Times.Once);
        }

        [Fact]
        public async Task GetByIdAsync_ReturnsNull_WhenMissing()
        {
            _repoMock.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((JobApplication)null!);

            var result = await _service.GetByIdAsync(99);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_ReturnsNull_WhenNotFound()
        {
            var incoming = new JobApplication { Id = 55, CompanyName = "A" };
            _repoMock.Setup(r => r.GetByIdAsync(55)).ReturnsAsync((JobApplication)null!);

            var result = await _service.UpdateAsync(55, incoming);

            Assert.Null(result);
        }

        [Fact]
        public async Task UpdateAsync_UpdatesFields_WhenFound()
        {
            var existing = new JobApplication { Id = 10, CompanyName = "Old", Position = "OldPos", Status = "Applied", DateApplied = DateTime.UtcNow.AddDays(-3) };
            var updatedPayload = new JobApplication { Id = 10, CompanyName = "New", Position = "NewPos", Status = "Interview", DateApplied = DateTime.UtcNow };

            _repoMock.Setup(r => r.GetByIdAsync(10)).ReturnsAsync(existing);
            _repoMock.Setup(r => r.UpdateAsync(It.IsAny<JobApplication>())).ReturnsAsync((JobApplication j) => j);

            var result = await _service.UpdateAsync(10, updatedPayload);

            Assert.NotNull(result);
            Assert.Equal("New", result.CompanyName);
            Assert.Equal("NewPos", result.Position);
            Assert.Equal("Interview", result.Status);
            _repoMock.Verify(r => r.UpdateAsync(It.Is<JobApplication>(j => j.Id == 10 && j.CompanyName == "New")), Times.Once);
        }

        [Fact]
        public async Task UpdateStatusAsync_ReturnsNull_WhenNotFound()
        {
            _repoMock.Setup(r => r.GetByIdAsync(123)).ReturnsAsync((JobApplication)null!);

            var result = await _service.UpdateStatusAsync(123, "Rejected");

            Assert.False(result);
        }

        [Fact]
        public async Task UpdateStatusAsync_UpdatesStatus_WhenFound()
        {
            var existing = new JobApplication { Id = 3, CompanyName = "C", Status = "Applied" };
            _repoMock.Setup(r => r.GetByIdAsync(3)).ReturnsAsync(existing);
            _repoMock.Setup(r => r.UpdateAsync(existing)).ReturnsAsync(existing);

            var result = await _service.UpdateStatusAsync(3, "Offer");

            Assert.True(result);
            _repoMock.Verify(r => r.UpdateAsync(It.Is<JobApplication>(j => j.Id == 3 && j.Status == "Offer")), Times.Once);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsFalse_WhenNotFound()
        {
            _repoMock.Setup(r => r.DeleteAsync(999)).ReturnsAsync(false);

            var result = await _service.DeleteAsync(999);

            Assert.False(result);
        }

        [Fact]
        public async Task DeleteAsync_ReturnsTrue_WhenDeleted()
        {
            _repoMock.Setup(r => r.DeleteAsync(5)).ReturnsAsync(true);

            var result = await _service.DeleteAsync(5);

            Assert.True(result);
        }
    }
}