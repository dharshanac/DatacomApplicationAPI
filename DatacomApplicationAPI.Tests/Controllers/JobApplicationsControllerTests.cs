using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using AutoMapper;
using DatacomApplicationAPI.Controllers;
using DatacomApplicationAPI.DTOs;
using DatacomApplicationAPI.Entities;
using DatacomApplicationAPI.Interfaces;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Moq;
using Xunit;

namespace DatacomApplicationAPI.Tests.Controllers
{
    public class JobApplicationsControllerTests
    {
        private readonly Mock<IJobApplicationService> _serviceMock;
        private readonly Mock<IMapper> _mapperMock;
        private readonly JobApplicationsController _controller;

        public JobApplicationsControllerTests()
        {
            _serviceMock = new Mock<IJobApplicationService>();
            _mapperMock = new Mock<IMapper>();
            _controller = new JobApplicationsController(_serviceMock.Object, _mapperMock.Object);

            // Ensure controller has an HttpContext (so Response headers are available)
            _controller.ControllerContext = new ControllerContext
            {
                HttpContext = new DefaultHttpContext()
            };
        }

        [Fact]
        public async Task GetAll_SetsXTotalCountHeader_AndReturnsDtos()
        {
            // Arrange
            var pageNumber = 1;
            var pageSize = 5;

            var entities = new List<JobApplication>
            {
                new JobApplication { Id = 1, CompanyName = "A", Position = "P1", Status = "Applied" },
                new JobApplication { Id = 2, CompanyName = "B", Position = "P2", Status = "Interview" }
            };

            var dtos = entities.Select(e => new JobApplicationDTO { Id = e.Id, CompanyName = e.CompanyName, Position = e.Position, Status = e.Status }).ToList();

            _serviceMock.Setup(s => s.CountAllAsync()).ReturnsAsync(42);
            _serviceMock.Setup(s => s.GetAllAsync(pageNumber, pageSize)).ReturnsAsync(entities);
            _mapperMock.Setup(m => m.Map<IEnumerable<JobApplicationDTO>>(It.IsAny<IEnumerable<JobApplication>>()))
                .Returns(dtos);

            // Act
            var result = await _controller.GetAll(pageNumber, pageSize);

            // Assert result is OkObjectResult with list
            var ok = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsAssignableFrom<IEnumerable<JobApplicationDTO>>(ok.Value);
            Assert.Equal(2, returned.Count());

            // Assert header
            Assert.True(_controller.Response.Headers.ContainsKey("X-Total-Count"));
            Assert.Equal("42", _controller.Response.Headers["X-Total-Count"].First());
        }

        [Fact]
        public async Task GetById_ReturnsOk_WhenFound()
        {
            // Arrange
            var entity = new JobApplication { Id = 10, CompanyName = "Company", Position = "Dev", Status = "Applied" };
            var dto = new JobApplicationDTO { Id = 10, CompanyName = "Company", Position = "Dev", Status = "Applied" };

            _serviceMock.Setup(s => s.GetByIdAsync(10)).ReturnsAsync(entity);
            _mapperMock.Setup(m => m.Map<JobApplicationDTO>(entity)).Returns(dto);

            // Act
            var result = await _controller.GetById(10);

            // Assert
            var ok = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<JobApplicationDTO>(ok.Value);
            Assert.Equal(dto.Id, returned.Id);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenMissing()
        {
            _serviceMock.Setup(s => s.GetByIdAsync(99)).ReturnsAsync((JobApplication)null!);

            var result = await _controller.GetById(99);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Create_ReturnsCreatedAt_WhenSuccessful()
        {
            // Arrange
            var createDto = new CreateJobApplicationDTO { CompanyName = "C", Position = "Dev" };
            var entity = new JobApplication { Id = 5, CompanyName = "C", Position = "Dev" };
            var returnedDto = new JobApplicationDTO { Id = 5, CompanyName = "C", Position = "Dev", Status = "Applied" };

            _mapperMock.Setup(m => m.Map<JobApplication>(createDto)).Returns(entity);
            _serviceMock.Setup(s => s.CreateAsync(entity)).ReturnsAsync(entity);
            _mapperMock.Setup(m => m.Map<JobApplicationDTO>(entity)).Returns(returnedDto);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var created = Assert.IsType<CreatedAtActionResult>(result);
            var value = Assert.IsType<JobApplicationDTO>(created.Value);
            Assert.Equal(5, value.Id);
            Assert.Equal(nameof(_controller.GetById), created.ActionName);
        }

        [Fact]
        public async Task Update_ReturnsBadRequest_OnIdMismatch()
        {
            var dto = new JobApplicationDTO { Id = 7, CompanyName = "X" };

            var result = await _controller.Update(8, dto);

            var bad = Assert.IsType<BadRequestObjectResult>(result);
            Assert.Equal("Id mismatch", bad.Value);
        }

        [Fact]
        public async Task Update_ReturnsNotFound_WhenServiceReturnsNull()
        {
            var dto = new JobApplicationDTO { Id = 7, CompanyName = "X" };
            var entity = new JobApplication { Id = 7, CompanyName = "X" };

            _mapperMock.Setup(m => m.Map<JobApplication>(dto)).Returns(entity);
            _serviceMock.Setup(s => s.UpdateAsync(dto.Id, entity)).ReturnsAsync((JobApplication)null!);

            var result = await _controller.Update(7, dto);

            Assert.IsType<NotFoundResult>(result);
        }

        [Fact]
        public async Task Update_ReturnsOk_WhenSuccessful()
        {
            var dto = new JobApplicationDTO { Id = 7, CompanyName = "X" };
            var entity = new JobApplication { Id = 7, CompanyName = "X" };
            var updatedEntity = new JobApplication { Id = 7, CompanyName = "X-updated" };
            var updatedDto = new JobApplicationDTO { Id = 7, CompanyName = "X-updated" };

            _mapperMock.Setup(m => m.Map<JobApplication>(dto)).Returns(entity);
            _serviceMock.Setup(s => s.UpdateAsync(dto.Id, entity)).ReturnsAsync(updatedEntity);
            _mapperMock.Setup(m => m.Map<JobApplicationDTO>(updatedEntity)).Returns(updatedDto);

            var result = await _controller.Update(7, dto);

            var ok = Assert.IsType<OkObjectResult>(result);
            var returned = Assert.IsType<JobApplicationDTO>(ok.Value);
            Assert.Equal("X-updated", returned.CompanyName);
        }

        [Fact]
        public async Task UpdateStatus_ReturnsNotFound_WhenUpdateFails()
        {
            var dto = new UpdateStatusDTO { Status = "Rejected" };

            _serviceMock
                .Setup(s => s.UpdateStatusAsync(9, dto.Status))
                .ReturnsAsync(false);

            var result = await _controller.UpdateStatus(9, dto);

            Assert.IsType<NotFoundResult>(result);

            _serviceMock.Verify(s => s.UpdateStatusAsync(9, dto.Status), Times.Once);
        }

        [Fact]
        public async Task UpdateStatus_ReturnsOk_WhenUpdateSucceeds()
        {
            var dto = new UpdateStatusDTO { Status = "Offer" };

            _serviceMock
                .Setup(s => s.UpdateStatusAsync(3, dto.Status))
                .ReturnsAsync(true);

            var result = await _controller.UpdateStatus(3, dto);

            Assert.IsType<OkResult>(result);

            _serviceMock.Verify(s => s.UpdateStatusAsync(3, dto.Status), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenDeleted()
        {
            _serviceMock.Setup(s => s.DeleteAsync(4)).ReturnsAsync(true);

            var result = await _controller.Delete(4);

            Assert.IsType<NoContentResult>(result);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenNotDeleted()
        {
            _serviceMock.Setup(s => s.DeleteAsync(4)).ReturnsAsync(false);

            var result = await _controller.Delete(4);

            Assert.IsType<NotFoundResult>(result);
        }
    }
}