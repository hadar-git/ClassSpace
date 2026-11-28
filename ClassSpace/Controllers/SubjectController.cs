using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClassSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private readonly ISubjectService _subjectService;

        public SubjectController(ISubjectService subjectService)
        {
            _subjectService = subjectService;
        }

        [HttpGet]
        public async Task<ActionResult<List<SubjectDto>>> Get()
        {
            return Ok(await _subjectService.GetSubjectsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SubjectDto>> Get(int id)
        {
            var subject = await _subjectService.GetSubjectAsync(id);
            if (subject == null)
                return NotFound();
            return Ok(subject);
        }

        [HttpPost]
        public async Task<ActionResult<SubjectDto>> Post([FromBody] SubjectDto subjectDto)
        {
            var created = await _subjectService.AddSubjectAsync(subjectDto);
            return CreatedAtAction(nameof(Get), new { id = created.SubjectId }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] SubjectDto subjectDto)
        {
            var updated = await _subjectService.UpdateSubjectAsync(id, subjectDto);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await _subjectService.DeleteSubjectAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}