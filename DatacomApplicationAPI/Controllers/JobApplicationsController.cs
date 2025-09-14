using AutoMapper;
using DatacomApplicationAPI.DTOs;
using DatacomApplicationAPI.Entities;
using DatacomApplicationAPI.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace DatacomApplicationAPI.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class JobApplicationsController : ControllerBase
    {
        private readonly IJobApplicationService _service;
        private readonly IMapper _mapper;

        public JobApplicationsController(IJobApplicationService service, IMapper mapper)
        {
            _service = service;
            _mapper = mapper;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int pageNumber = 1, [FromQuery] int pageSize = 5)
        {
            var total = await _service.CountAllAsync();
            var applications = await _service.GetAllAsync(pageNumber, pageSize);

            Response.Headers.Append("x-total-count", total.ToString());

            var dtos = _mapper.Map<IEnumerable<JobApplicationDTO>>(applications);
            return Ok(dtos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var jobApp = await _service.GetByIdAsync(id);
            if (jobApp == null) return NotFound();

            var dto = _mapper.Map<JobApplicationDTO>(jobApp);
            return Ok(dto);
        }

        [HttpPost]
        public async Task<IActionResult> Create(CreateJobApplicationDTO dto)
        {
            var jobApp = _mapper.Map<JobApplication>(dto);
            var created = await _service.CreateAsync(jobApp);

            var createdDto = _mapper.Map<JobApplicationDTO>(created);
            return CreatedAtAction(nameof(GetById), new { id = createdDto.Id }, createdDto);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, JobApplicationDTO dto)
        {
            if (id != dto.Id) return BadRequest("Id mismatch");

            var jobApp = _mapper.Map<JobApplication>(dto);
            var updated = await _service.UpdateAsync(id, jobApp);

            if (updated == null) return NotFound();

            var updatedDto = _mapper.Map<JobApplicationDTO>(updated);
            return Ok(updatedDto);
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(int id, [FromBody] UpdateStatusDTO dto)
        {
            var updated = await _service.UpdateStatusAsync(id, dto.Status);
            if (!updated) return NotFound();

            return Ok();
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var deleted = await _service.DeleteAsync(id);
            return deleted ? NoContent() : NotFound();
        }
    }
}