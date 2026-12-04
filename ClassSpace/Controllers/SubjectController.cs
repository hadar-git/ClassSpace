using BLL.Services;
using DTO;
using Microsoft.AspNetCore.Mvc;

namespace ClassSpace.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SubjectController : ControllerBase
    {
        private ISubjectService subjectService;

        public SubjectController(ISubjectService subjectService)
        {
            this.subjectService = subjectService;
        }

        [HttpGet]
        public async Task<ActionResult<List<SubjectDto>>> Get()
        {
            return Ok(await subjectService.GetSubjectsAsync());
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<SubjectDto>> Get(int id)
        {
            var subject = await subjectService.GetSubjectAsync(id);
            if (subject == null)
                return NotFound();
            return Ok(subject);
        }

        [HttpPost]
        public async Task<ActionResult<SubjectDto>> Post([FromBody] SubjectPostDto subjectDto)
        {
            var created = await subjectService.AddSubjectAsync(subjectDto);
            return CreatedAtAction(nameof(Get), new { id = created.SubjectId }, created);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult> Put(int id, [FromBody] SubjectPostDto subjectDto)
        {
            var updated = await subjectService.UpdateSubjectAsync(id, subjectDto);
            if (!updated)
                return NotFound();
            return NoContent();
        }

        [HttpDelete("{id}")]
        public async Task<ActionResult> Delete(int id)
        {
            var deleted = await subjectService.DeleteSubjectAsync(id);
            if (!deleted)
                return NotFound();
            return NoContent();
        }
    }
}